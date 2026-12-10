#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
namespace Stics_ET {
class SticsPenmanStdRate
{
    private:
        double potentialEvapotranspiration ;
    public:
        SticsPenmanStdRate();
        double getpotentialEvapotranspiration();
        void setpotentialEvapotranspiration(double _potentialEvapotranspiration);

};
}
