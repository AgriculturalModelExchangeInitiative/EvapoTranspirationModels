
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
class PriestleyTaylorPotentialET
{
    private:
        double alphaPT ;
    public:
        PriestleyTaylorPotentialET();
        void Calculate_Model(SticsPriestleyTaylorStdState &s, SticsPriestleyTaylorStdState &s1, SticsPriestleyTaylorStdRate &r, SticsPriestleyTaylorStdAuxiliary &a, SticsPriestleyTaylorStdExogenous &ex);
        double priestley_taylor_from_equilibrium(double equilibrium_evaporation, double alpha_pt);
        double getalphaPT();
        void setalphaPT(double _alphaPT);

};
}
