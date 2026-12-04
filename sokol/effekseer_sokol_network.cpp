// effekseer_sokol_network.cpp - Sokol.NET: sending an effect to a running live link, as the Effekseer editor's Network
// panel does (Effekseer's own client). The receiving end is the plugin's server (StartNetwork / UpdateNetwork): a game, the
// GameEditor, or a game on a phone. Tools use it to push an effect to a device; the probe uses it to test the link.

#include <chrono>
#include <thread>

#include <Effekseer/Effekseer.h>
#include <Effekseer/Network/Effekseer.Client.h>

#define EFFEKSEER_SOKOL_TYPES_ONLY
#include "effekseer_sokol.h"

extern "C" EFFEKSEER_SOKOL_API int32_t EffekseerSokolLiveLinkSend(const char* host, int32_t port, const uint16_t* key, void* data, int32_t size)
{
#if defined(__EFFEKSEER_NETWORK_ENABLED__)
	auto client = Effekseer::Client::Create();
	if (client == nullptr || !client->Start(host, (uint16_t)port)) return 0;
	client->Reload((const char16_t*)key, data, size);
	// the session sends from its update: pump it briefly, then close
	for (int i = 0; i < 20 && client->IsConnected(); i++)
	{
		client->Update();
		std::this_thread::sleep_for(std::chrono::milliseconds(5));
	}
	client->Stop();
	return 1;
#else
	return 0;
#endif
}
