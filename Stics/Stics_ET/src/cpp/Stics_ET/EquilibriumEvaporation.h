
#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
#include "SticsPriestleyTaylorStdState.h"
#include "SticsPriestleyTaylorStdRate.h"
#include "SticsPriestleyTaylorStdAuxiliary.h"
#include "SticsPriestleyTaylorStdExogenous.h"
namespace Stics_ET {
class EquilibriumEvaporation
{
    private:
    public:
        EquilibriumEvaporation();
        void Calculate_Model(SticsPriestleyTaylorStdState &s, SticsPriestleyTaylorStdState &s1, SticsPriestleyTaylorStdRate &r, SticsPriestleyTaylorStdAuxiliary &a, SticsPriestleyTaylorStdExogenous &ex);
        double equilibrium_from_intermediates(double slope, double psychrometric_constant, double net_radiation);

};
}
