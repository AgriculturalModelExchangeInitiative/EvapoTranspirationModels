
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
class ReferenceEvapotranspiration
{
    private:
        double height_nn ;
        double latent_heat_of_vaporization ;
    public:
        ReferenceEvapotranspiration();
        void Calculate_Model(EvapotranspirationState &s, EvapotranspirationState &s1, EvapotranspirationRate &r, EvapotranspirationAuxiliary &a, EvapotranspirationExogenous &ex);
        double getheight_nn();
        void setheight_nn(double _height_nn);
        double getlatent_heat_of_vaporization();
        void setlatent_heat_of_vaporization(double _latent_heat_of_vaporization);

};
}
