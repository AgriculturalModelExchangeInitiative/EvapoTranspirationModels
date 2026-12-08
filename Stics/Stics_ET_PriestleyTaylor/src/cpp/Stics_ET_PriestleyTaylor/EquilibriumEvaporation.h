
#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
#include "SticsPriestleyTaylorState.h"
#include "SticsPriestleyTaylorRate.h"
#include "SticsPriestleyTaylorAuxiliary.h"
#include "SticsPriestleyTaylorExogenous.h"
namespace Stics_ET_PriestleyTaylor {
class EquilibriumEvaporation
{
    private:
    public:
        EquilibriumEvaporation();
        void Calculate_Model(SticsPriestleyTaylorState &s, SticsPriestleyTaylorState &s1, SticsPriestleyTaylorRate &r, SticsPriestleyTaylorAuxiliary &a, SticsPriestleyTaylorExogenous &ex);
        double equilibrium_from_intermediates(double slope, double psychrometric_constant, double net_radiation);

};
}
