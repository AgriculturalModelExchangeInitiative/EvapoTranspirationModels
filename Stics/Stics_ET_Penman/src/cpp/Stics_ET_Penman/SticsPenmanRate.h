#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
namespace Stics_ET_Penman {
class SticsPenmanRate
{
    private:
        double potentialEvapotranspiration ;
    public:
        SticsPenmanRate();
        double getpotentialEvapotranspiration();
        void setpotentialEvapotranspiration(double _potentialEvapotranspiration);

};
}
