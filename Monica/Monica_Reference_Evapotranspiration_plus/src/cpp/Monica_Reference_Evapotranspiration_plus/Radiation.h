
#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
#include "AMEIRefETPlusState.h"
#include "AMEIRefETPlusRate.h"
#include "AMEIRefETPlusAuxiliary.h"
#include "AMEIRefETPlusExogenous.h"
namespace Monica_Reference_Evapotranspiration_plus {
class Radiation
{
    private:
        double latitude ;
    public:
        Radiation();
        void Calculate_Model(AMEIRefETPlusState &s, AMEIRefETPlusState &s1, AMEIRefETPlusRate &r, AMEIRefETPlusAuxiliary &a, AMEIRefETPlusExogenous &ex);
        double bound(double lower, double value, double upper);
        std::tuple<double,double,double> calc_declinations(double latitude, int julian_day);
        double calc_astronomic_daylength(double latitude, int julian_day);
        double calc_effective_daylength(double latitude, int julian_day);
        double calc_photoperiodic_daylength(double latitude, int julian_day);
        double getlatitude();
        void setlatitude(double _latitude);

};
}
