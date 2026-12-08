
#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
#include "SticsPenmanState.h"
#include "SticsPenmanRate.h"
#include "SticsPenmanAuxiliary.h"
#include "SticsPenmanExogenous.h"
namespace Stics_ET_Penman {
class PenmanPotentialET
{
    private:
    public:
        PenmanPotentialET();
        void Calculate_Model(SticsPenmanState &s, SticsPenmanState &s1, SticsPenmanRate &r, SticsPenmanAuxiliary &a, SticsPenmanExogenous &ex);
        double penman_from_intermediates(double net_radiation, double latent_heat, double slope, double psychrometric_constant, double saturation_deficit, double wind_speed);

};
}
