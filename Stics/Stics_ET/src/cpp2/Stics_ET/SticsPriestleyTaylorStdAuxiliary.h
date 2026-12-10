#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>

namespace Stics_ET {
struct SticsPriestleyTaylorStdAuxiliary
{
    double slopeVapourPressure{1.0975};
    double netRadiationEquivalentEvaporation{0.0};
    double psychrometricConstant{0.0};
    double equilibriumEvaporation{0.0};
};
}