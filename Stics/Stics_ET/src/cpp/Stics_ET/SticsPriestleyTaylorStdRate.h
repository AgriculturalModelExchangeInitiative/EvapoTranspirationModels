#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
namespace Stics_ET {
class SticsPriestleyTaylorStdRate
{
    private:
        double potentialEvapotranspiration ;
    public:
        SticsPriestleyTaylorStdRate();
        double getpotentialEvapotranspiration();
        void setpotentialEvapotranspiration(double _potentialEvapotranspiration);

};
}
