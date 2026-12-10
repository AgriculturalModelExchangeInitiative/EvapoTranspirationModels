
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
class StomataResistance
{
    private:
        double saturation_beta ;
        double stomata_conductance_alpha ;
        int carboxylation_pathway ;
    public:
        StomataResistance();
        void Calculate_Model(EvapotranspirationState &s, EvapotranspirationState &s1, EvapotranspirationRate &r, EvapotranspirationAuxiliary &a, EvapotranspirationExogenous &ex);
        double getsaturation_beta();
        void setsaturation_beta(double _saturation_beta);
        double getstomata_conductance_alpha();
        void setstomata_conductance_alpha(double _stomata_conductance_alpha);
        int getcarboxylation_pathway();
        void setcarboxylation_pathway(int _carboxylation_pathway);

};
}
