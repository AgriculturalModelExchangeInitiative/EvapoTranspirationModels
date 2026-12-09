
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
class SaturationVaporPressureDeficit
{
    private:
    public:
        SaturationVaporPressureDeficit();
        void Calculate_Model(EvapotranspirationState &s, EvapotranspirationState &s1, EvapotranspirationRate &r, EvapotranspirationAuxiliary &a, EvapotranspirationExogenous &ex);

};
}
