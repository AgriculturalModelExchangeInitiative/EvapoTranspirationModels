#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>

namespace Stics_ET {
struct SticsPenmanOriginalAuxiliary
{
    double psychrometricConstant{0.0};
    double latentHeat{0.0};
    double slopeVapourPressure{0.0};
    double saturationDeficit{0.0};
    double saturationVapourPressure{0.0};
    double extraterrestrialRadiation{0.0};
    double solarDeclination{0.0};
    double insolationFraction{0.0};
    double netLongwaveRadiation{0.0};
    double netRadiation{0.0};
};
}