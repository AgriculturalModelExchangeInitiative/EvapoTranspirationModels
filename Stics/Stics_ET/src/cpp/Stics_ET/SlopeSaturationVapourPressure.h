
#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
#include "SticsPriestleyTaylorOriginalState.h"
#include "SticsPriestleyTaylorOriginalRate.h"
#include "SticsPriestleyTaylorOriginalAuxiliary.h"
#include "SticsPriestleyTaylorOriginalExogenous.h"
namespace Stics_ET {
class SlopeSaturationVapourPressure
{
    private:
    public:
        SlopeSaturationVapourPressure();
        void Calculate_Model(SticsPriestleyTaylorOriginalState &s, SticsPriestleyTaylorOriginalState &s1, SticsPriestleyTaylorOriginalRate &r, SticsPriestleyTaylorOriginalAuxiliary &a, SticsPriestleyTaylorOriginalExogenous &ex);
        double tvar(double temperature);

};
}
