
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
class PsychrometricConstant
{
    private:
        double atmosphericPressure ;
    public:
        PsychrometricConstant();
        void Calculate_Model(SticsPriestleyTaylorOriginalState &s, SticsPriestleyTaylorOriginalState &s1, SticsPriestleyTaylorOriginalRate &r, SticsPriestleyTaylorOriginalAuxiliary &a, SticsPriestleyTaylorOriginalExogenous &ex);
        double getatmosphericPressure();
        void setatmosphericPressure(double _atmosphericPressure);

};
}
