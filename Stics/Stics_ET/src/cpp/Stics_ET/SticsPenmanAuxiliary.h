#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
namespace Stics_ET {
class SticsPenmanAuxiliary
{
    private:
        double slopeVapourPressure ;
        double saturationDeficit ;
        double saturationVapourPressure ;
        double psychrometricConstant ;
        double extraterrestrialRadiation ;
        double solarDeclination ;
        double insolationFraction ;
        double netLongwaveRadiation ;
        double netRadiation ;
    public:
        SticsPenmanAuxiliary();
        double getslopeVapourPressure();
        void setslopeVapourPressure(double _slopeVapourPressure);
        double getsaturationDeficit();
        void setsaturationDeficit(double _saturationDeficit);
        double getsaturationVapourPressure();
        void setsaturationVapourPressure(double _saturationVapourPressure);
        double getpsychrometricConstant();
        void setpsychrometricConstant(double _psychrometricConstant);
        double getextraterrestrialRadiation();
        void setextraterrestrialRadiation(double _extraterrestrialRadiation);
        double getsolarDeclination();
        void setsolarDeclination(double _solarDeclination);
        double getinsolationFraction();
        void setinsolationFraction(double _insolationFraction);
        double getnetLongwaveRadiation();
        void setnetLongwaveRadiation(double _netLongwaveRadiation);
        double getnetRadiation();
        void setnetRadiation(double _netRadiation);

};
}
