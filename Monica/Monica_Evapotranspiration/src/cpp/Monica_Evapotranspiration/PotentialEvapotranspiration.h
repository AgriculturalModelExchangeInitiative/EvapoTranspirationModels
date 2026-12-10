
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
class PotentialEvapotranspiration
{
    private:
        double potential_evapotranspiration_cap ;
    public:
        PotentialEvapotranspiration();
        void Calculate_Model(EvapotranspirationState &s, EvapotranspirationState &s1, EvapotranspirationRate &r, EvapotranspirationAuxiliary &a, EvapotranspirationExogenous &ex);
        double getpotential_evapotranspiration_cap();
        void setpotential_evapotranspiration_cap(double _potential_evapotranspiration_cap);

};
}
