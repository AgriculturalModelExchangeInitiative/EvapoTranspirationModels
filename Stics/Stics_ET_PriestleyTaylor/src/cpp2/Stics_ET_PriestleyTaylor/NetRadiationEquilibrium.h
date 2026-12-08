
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
class NetRadiationEquilibrium
{
private:
    double albedo{0.20};
    double latentHeat{2.5};
    double transmissionCoefficient{0.72};
    double netLongwaveConstant{0.9504};
public:
    NetRadiationEquilibrium();

    void Calculate_Model(SticsPriestleyTaylorState &s, SticsPriestleyTaylorState &s1, SticsPriestleyTaylorRate &r, SticsPriestleyTaylorAuxiliary &a, SticsPriestleyTaylorExogenous &ex);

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