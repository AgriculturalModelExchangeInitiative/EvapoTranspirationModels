
#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
#include "EvapotranspirationState.h"
#include "EvapotranspirationRate.h"
#include "EvapotranspirationAuxiliary.h"
#include "EvapotranspirationExogenous.h"
namespace Monica_Evapotranspiration {
class NetRadiation
{
    private:
        double height_nn ;
        double reference_albedo ;
    public:
        NetRadiation();
        void Calculate_Model(EvapotranspirationState &s, EvapotranspirationState &s1, EvapotranspirationRate &r, EvapotranspirationAuxiliary &a, EvapotranspirationExogenous &ex);
        double getheight_nn();
        void setheight_nn(double _height_nn);
        double getreference_albedo();
        void setreference_albedo(double _reference_albedo);

};
}
