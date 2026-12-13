#pragma once

// Mouse aim as an engine patch: raw mouse counts become uncapped turn values on ctrl+0x3C (body heading path) and
// pitch deltas on ApplyLook — not stick ±1 / stick^3 / lookAccel. Wide flicks stay linear × sens. See docs/findings.md.

class PS2Runtime;

void kzAimInstall(PS2Runtime &runtime);

#include <cstdint>

// Local player 0's entity (0 until its controller has run once). EE thread only. Its camera object is player+0x3C.
uint32_t kzAimPlayer();
