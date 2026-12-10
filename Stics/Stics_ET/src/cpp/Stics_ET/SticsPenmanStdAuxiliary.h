#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
namespace Stics_ET {
class SticsPenmanStdAuxiliary
{
    private:
        double netRadiation ;
        double slopeVapourPressure ;
        double saturationDeficit ;
        double psychrometricConstant ;
    public:
        SticsPenmanStdAuxiliary();
        double getnetRadiation();
        void setnetRadiation(double _netRadiation);
        double getslopeVapourPressure();
        void setslopeVapourPressure(double _slopeVapourPressure);
        double getsaturationDeficit();
        void setsaturationDeficit(double _saturationDeficit);
        double getpsychrometricConstant();
        void setpsychrometricConstant(double _psychrometricConstant);

};
}
