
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
class NetRadiationEquilibrium
{
    private:
        double albedo ;
        double latentHeat ;
        double transmissionCoefficient ;
        double netLongwaveConstant ;
    public:
        NetRadiationEquilibrium();
        void Calculate_Model(SticsPriestleyTaylorOriginalState &s, SticsPriestleyTaylorOriginalState &s1, SticsPriestleyTaylorOriginalRate &r, SticsPriestleyTaylorOriginalAuxiliary &a, SticsPriestleyTaylorOriginalExogenous &ex);
        double getalbedo();
        void setalbedo(double _albedo);
        double getlatentHeat();
        void setlatentHeat(double _latentHeat);
        double gettransmissionCoefficient();
        void settransmissionCoefficient(double _transmissionCoefficient);
        double getnetLongwaveConstant();
        void setnetLongwaveConstant(double _netLongwaveConstant);

};
}
