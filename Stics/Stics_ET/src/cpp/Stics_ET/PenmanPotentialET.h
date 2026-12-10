
#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
#include "SticsPenmanStdState.h"
#include "SticsPenmanStdRate.h"
#include "SticsPenmanStdAuxiliary.h"
#include "SticsPenmanStdExogenous.h"
namespace Stics_ET {
class PenmanPotentialET
{
    private:
    public:
        PenmanPotentialET();
        void Calculate_Model(SticsPenmanStdState &s, SticsPenmanStdState &s1, SticsPenmanStdRate &r, SticsPenmanStdAuxiliary &a, SticsPenmanStdExogenous &ex);
        double penman_from_intermediates(double net_radiation, double latent_heat, double slope, double psychrometric_constant, double saturation_deficit, double wind_speed);

};
}
