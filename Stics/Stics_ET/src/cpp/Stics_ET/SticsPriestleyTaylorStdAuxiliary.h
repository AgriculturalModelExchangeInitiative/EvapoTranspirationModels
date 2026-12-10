#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
namespace Stics_ET {
class SticsPriestleyTaylorStdAuxiliary
{
    private:
        double slopeVapourPressure ;
        double netRadiationEquivalentEvaporation ;
        double psychrometricConstant ;
        double equilibriumEvaporation ;
    public:
        SticsPriestleyTaylorStdAuxiliary();
        double getslopeVapourPressure();
        void setslopeVapourPressure(double _slopeVapourPressure);
        double getnetRadiationEquivalentEvaporation();
        void setnetRadiationEquivalentEvaporation(double _netRadiationEquivalentEvaporation);
        double getpsychrometricConstant();
        void setpsychrometricConstant(double _psychrometricConstant);
        double getequilibriumEvaporation();
        void setequilibriumEvaporation(double _equilibriumEvaporation);

};
}
