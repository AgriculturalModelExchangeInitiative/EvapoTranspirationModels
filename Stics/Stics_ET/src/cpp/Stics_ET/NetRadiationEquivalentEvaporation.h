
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
class NetRadiationEquivalentEvaporation
{
    private:
        double latentHeat ;
    public:
        NetRadiationEquivalentEvaporation();
        void Calculate_Model(SticsPriestleyTaylorStdState &s, SticsPriestleyTaylorStdState &s1, SticsPriestleyTaylorStdRate &r, SticsPriestleyTaylorStdAuxiliary &a, SticsPriestleyTaylorStdExogenous &ex);
        double getlatentHeat();
        void setlatentHeat(double _latentHeat);

};
}
