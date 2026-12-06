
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
namespace stics_pt_pkg {
class PriestleyTaylorReferenceET
{
    private:
        double alphaPT ;
    public:
        PriestleyTaylorReferenceET();
        void Calculate_Model(SticsPriestleyTaylorState &s, SticsPriestleyTaylorState &s1, SticsPriestleyTaylorRate &r, SticsPriestleyTaylorAuxiliary &a, SticsPriestleyTaylorExogenous &ex);
        double priestley_taylor_from_equilibrium(double equilibrium_evaporation, double alpha_pt);
        double getalphaPT();
        void setalphaPT(double _alphaPT);

};
}
