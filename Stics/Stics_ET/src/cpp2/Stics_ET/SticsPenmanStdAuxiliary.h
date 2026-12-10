#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>

namespace Stics_ET {
struct SticsPenmanStdAuxiliary
{
    double netRadiation{2.2186};
    double slopeVapourPressure{1.0975};
    double saturationDeficit{7.0375};
    double psychrometricConstant{0.0};
};
}