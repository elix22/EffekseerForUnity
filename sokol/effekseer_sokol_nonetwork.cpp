// effekseer_sokol_nonetwork.cpp - Sokol.NET: the game library's stand-in for Dev/Cpp/common/EffekseerPluginNetwork.cpp.
//
// A game library has no network code (only the editor library, EFFEKSEER_SOKOL_LIVE_LINK=ON, links the live link with
// the Effekseer editor). Upstream's file dereferences the server it could not create in a build without
// __EFFEKSEER_NETWORK_ENABLED__, so this one replaces it: the same Network class and C functions, doing nothing.

#include "../Dev/Cpp/common/EffekseerPluginNetwork.h"

#define EFFEKSEER_SOKOL_TYPES_ONLY
#include "effekseer_sokol.h"

namespace EffekseerPlugin
{
std::shared_ptr<Network> Network::instance;
Network::Network() {}
Network::~Network() {}
bool Network::Start(uint16_t) { return false; }
void Network::Stop() {}
void Network::Update() {}
void Network::Register(const char16_t*, Effekseer::EffectRef) {}
void Network::Unregister(Effekseer::EffectRef) {}
bool Network::IsRunning() const { return false; }
std::shared_ptr<Network>& Network::GetInstance()
{
	if (instance == nullptr) instance = std::make_shared<Network>();
	return instance;
}
} // namespace EffekseerPlugin

extern "C"
{
	EFFEKSEER_SOKOL_API int32_t StartNetwork(int32_t) { return 0; }
	EFFEKSEER_SOKOL_API void StopNetwork(void) {}
	EFFEKSEER_SOKOL_API void UpdateNetwork(void) {}
}
