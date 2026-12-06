#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
namespace stics_penman_pkg {
class SticsPenmanRate
{
    private:
        double referenceEvapotranspiration ;
    public:
        SticsPenmanRate();
        double getreferenceEvapotranspiration();
        void setreferenceEvapotranspiration(double _referenceEvapotranspiration);

};
}
