#!/usr/bin/env python3
"""Every struct in bindings/csharp/Effekseer.cs must have the same size in C# as in C (sokol/effekseer_sokol.h).

The generator can compile cleanly and still drop or mistype a field; sokol/effekseer_sokol_graphics.cpp then checks the
C structs against the plugin's C++ ones. Run on a 64-bit host and on a 32-bit target, each time with and without WEB.
Every struct must also be blittable (no plain bool / string field, which DllImport marshals), and the C# side measures
`sizeof(T)` with CS8500 (size of a managed type) as an error.

  python3 sokol/checks/structcheck.py [--cc "clang"] [--rid win-x86] [--web]
Exit 0 = all sizes match. Needs a C compiler and the .NET SDK (10)."""
import argparse, os, re, shutil, subprocess, sys, tempfile

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
ap = argparse.ArgumentParser()
ap.add_argument('--cc', default=os.environ.get('CC', 'cc'))
ap.add_argument('--rid', default='', help='e.g. win-x86 for the 32-bit check (self-contained run)')
ap.add_argument('--web', action='store_true', help='compile the C# with WEB defined')
ap.add_argument('--keep', action='store_true')
a = ap.parse_args()

cs = open(os.path.join(ROOT, 'bindings', 'csharp', 'Effekseer.cs'), encoding='utf-8').read()
if '// FIXME' in cs or '???' in cs:
    sys.exit('FAIL: Effekseer.cs contains // FIXME or ??? - a field or argument was not translated')
names = sorted(set(re.findall(r'^public (?:unsafe )?struct (Effekseer\w+)\b', cs, re.M)))
hdr = open(os.path.join(ROOT, 'sokol', 'effekseer_sokol.h'), encoding='utf-8').read()
known = [n for n in names if re.search(r'\}\s*' + n + r'\s*;', hdr)]
helpers = [n for n in names if n not in known]   # C#-only helper types
if not known:
    sys.exit('FAIL: no structs found')
marshalled, struct = set(), None
for line in cs.splitlines():
    m = re.match(r'public (?:unsafe )?struct (Effekseer\w+)\b', line)
    struct = m.group(1) if m else struct
    if struct and re.match(r'\s*(?:\[M\([^)]*\)\]\s*)?public (?:bool|string) \w+;', line):
        marshalled.add(struct)
if marshalled:
    sys.exit(f'FAIL: not blittable (a plain bool / string field): {", ".join(sorted(marshalled))}')

work = tempfile.mkdtemp(prefix='efkstructs_')
try:
    with open(os.path.join(work, 'sizes.c'), 'w') as f:
        f.write('#include "effekseer_sokol.h"\n#include <stdio.h>\nint main(void){\n')
        f.write(''.join(f'printf("{n} %d\\n",(int)sizeof({n}));\n' for n in known))
        f.write('return 0;}\n')
    exe = os.path.join(work, 'sizes.exe' if os.name == 'nt' else 'sizes')
    inc = os.path.join(ROOT, 'sokol')
    if os.path.splitext(os.path.basename(a.cc.split()[0]))[0].lower() == 'cl':   # MSVC (not clang)
        cmd = [a.cc, '/nologo', f'/I{inc}', os.path.join(work, 'sizes.c'), f'/Fe{exe}', f'/Fo{work}{os.sep}']
    else:
        cmd = a.cc.split() + ['-std=gnu17', f'-I{inc}', os.path.join(work, 'sizes.c'), '-o', exe]
    subprocess.run(cmd, check=True)
    c_sizes = dict(l.split() for l in subprocess.run([exe], check=True, capture_output=True, text=True).stdout.splitlines())

    proj = os.path.join(work, 'cs')
    os.makedirs(proj)
    shutil.copy(os.path.join(ROOT, 'bindings', 'csharp', 'Effekseer.cs'), proj)
    defines = 'WEB' if a.web else ''
    with open(os.path.join(proj, 'check.csproj'), 'w') as f:
        f.write(f'''<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework>
<AllowUnsafeBlocks>true</AllowUnsafeBlocks><Nullable>disable</Nullable><ImplicitUsings>disable</ImplicitUsings>
<NoWarn>CS0649;CS0169;CS8981;CS0414</NoWarn><WarningsAsErrors>CS8500</WarningsAsErrors><DefineConstants>$(DefineConstants);{defines}</DefineConstants></PropertyGroup></Project>''')
    with open(os.path.join(proj, 'Program.cs'), 'w') as f:
        f.write('using System; using System.Runtime.InteropServices; using static Sokol.Effekseer;\n'
                'static unsafe class P { static void Main() {\n'
                + ''.join(f'Console.WriteLine("{n} " + sizeof({n}));\n' for n in known) + '} }\n')
    run = ['dotnet', 'run', '-c', 'Release', '--project', proj]
    if a.rid:
        run += ['-r', a.rid, '--self-contained', 'true']
    r = subprocess.run(run, capture_output=True, text=True)
    if r.returncode != 0:
        print(r.stdout[-4000:], r.stderr[-2000:])
        sys.exit('FAIL: the C# check did not build or run (CS8500 = a struct holds a managed reference)')
    out = r.stdout
    cs_sizes = dict(l.split() for l in out.splitlines() if l.startswith('Effekseer'))

    bad = [(n, c_sizes.get(n), cs_sizes.get(n)) for n in known if c_sizes.get(n) != cs_sizes.get(n)]
    print(f'{len(known)} structs compared ({a.rid or "host"}{", WEB" if a.web else ""}); C#-only helpers: {", ".join(helpers) or "none"}')
    for n, c, s in bad:
        print(f'  MISMATCH {n}: C {c} bytes, C# {s} bytes')
    if bad:
        sys.exit(f'FAIL: {len(bad)} struct(s) differ')
    print('PASS: every struct has the same size in C and C#')
finally:
    if not a.keep:
        shutil.rmtree(work, ignore_errors=True)
