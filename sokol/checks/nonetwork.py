#!/usr/bin/env python3
"""A game library of Effekseer must not be able to use the network: no socket function among its imports.
The live link with the Effekseer editor is only in the editor library (EFFEKSEER_SOKOL_LIVE_LINK=ON, libs/<desktop>/editor).
  python3 sokol/checks/nonetwork.py <libeffekseer.so|.dylib|effekseer.dll|effekseer.a|framework binary>
Uses $NM or nm (-u: undefined symbols; -D for a .so); dumpbin /imports for a .dll."""
import os, re, subprocess, sys
lib = sys.argv[1]
NET = {'socket', 'connect', 'bind', 'listen', 'accept', 'send', 'recv', 'sendto', 'recvfrom', 'getaddrinfo', 'gethostbyname',
       'select', 'setsockopt', 'shutdown', 'WSAStartup', 'closesocket', 'inet_pton', 'inet_addr', 'htons'}
if lib.lower().endswith('.dll'):
    out = subprocess.run(['dumpbin', '/imports', lib], capture_output=True, text=True, check=True).stdout
    bad = sorted({m for m in re.findall(r'\s([A-Za-z_]\w+)\s*$', out, re.M) if m in NET})
    # Winsock functions are often imported by ordinal: report the DLL and everything taken from it
    for m in re.finditer(r'^\s*(ws2_32\.dll|wsock32\.dll)\s*$(.*?)(?=^\s*\S+\.dll\s*$|\Z)', out, re.M | re.S | re.I):
        print(m.group(1) + ' imports:\n' + '\n'.join(l for l in m.group(2).splitlines() if l.strip())[:2000])
        bad.append(m.group(1))
else:
    args = [os.environ.get('NM', 'nm'), '-u'] + (['-D'] if lib.endswith('.so') else [])
    out = subprocess.run(args + [lib], capture_output=True, text=True, check=True).stdout
    names = {re.sub(r'@.*$', '', n).lstrip('_') for n in re.findall(r'(\S+)\s*$', out, re.M)}
    bad = sorted(n for n in names if n in NET)
if bad:
    sys.exit(f'FAIL: {os.path.basename(lib)} can use the network: {", ".join(bad)}')
print(f'PASS: {os.path.basename(lib)} imports no socket function')
