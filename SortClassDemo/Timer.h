#pragma once

#include <chrono>

// 간단한 타이머 유틸리티: millisecond 단위 tick 반환
inline long get_tick()
{
	using namespace std::chrono;
	return static_cast<long>(duration_cast<milliseconds>(steady_clock::now().time_since_epoch()).count());
}

// tick 차이를 계산 (t2 - t1)
inline long diff_tick(long t1, long t2)
{
	return t2 - t1;
}

