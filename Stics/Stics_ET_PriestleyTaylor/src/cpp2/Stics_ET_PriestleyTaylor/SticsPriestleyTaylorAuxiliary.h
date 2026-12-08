#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>

namespace Stics_ET_PriestleyTaylor {
struct SticsPriestleyTaylorAuxiliary
{
    double psychrometricConstant{0.0};
    double slopeVapourPressure{0.0};
    double netRadiationEquivalentEvaporation{0.0};
    double equilibriumEvaporation{0.0};
};
}