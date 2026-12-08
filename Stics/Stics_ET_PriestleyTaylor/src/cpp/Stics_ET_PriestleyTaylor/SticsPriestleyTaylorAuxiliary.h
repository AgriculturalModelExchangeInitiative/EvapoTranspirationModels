#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
namespace Stics_ET_PriestleyTaylor {
class SticsPriestleyTaylorAuxiliary
{
    private:
        double psychrometricConstant ;
        double slopeVapourPressure ;
        double netRadiationEquivalentEvaporation ;
        double equilibriumEvaporation ;
    public:
        SticsPriestleyTaylorAuxiliary();
        double getpsychrometricConstant();
        void setpsychrometricConstant(double _psychrometricConstant);
        double getslopeVapourPressure();
        void setslopeVapourPressure(double _slopeVapourPressure);
        double getnetRadiationEquivalentEvaporation();
        void setnetRadiationEquivalentEvaporation(double _netRadiationEquivalentEvaporation);
        double getequilibriumEvaporation();
        void setequilibriumEvaporation(double _equilibriumEvaporation);

};
}
