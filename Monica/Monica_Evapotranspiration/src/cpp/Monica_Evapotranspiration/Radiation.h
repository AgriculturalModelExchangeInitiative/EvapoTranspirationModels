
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
class Radiation
{
    private:
        double latitude ;
    public:
        Radiation();
        void Calculate_Model(EvapotranspirationState &s, EvapotranspirationState &s1, EvapotranspirationRate &r, EvapotranspirationAuxiliary &a, EvapotranspirationExogenous &ex);
        double bound(double lower, double value, double upper);
        std::tuple<double,double,double> calc_declinations(double latitude, int julian_day);
        double calc_astronomic_daylength(double latitude, int julian_day);
        double calc_effective_daylength(double latitude, int julian_day);
        double calc_photoperiodic_daylength(double latitude, int julian_day);
        double getlatitude();
        void setlatitude(double _latitude);

};
}
