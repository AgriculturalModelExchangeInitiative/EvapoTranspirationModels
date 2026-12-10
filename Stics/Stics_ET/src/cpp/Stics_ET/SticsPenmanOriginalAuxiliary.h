#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
namespace Stics_ET {
class SticsPenmanOriginalAuxiliary
{
    private:
        double psychrometricConstant ;
        double latentHeat ;
        double slopeVapourPressure ;
        double saturationDeficit ;
        double saturationVapourPressure ;
        double extraterrestrialRadiation ;
        double solarDeclination ;
        double insolationFraction ;
        double netLongwaveRadiation ;
        double netRadiation ;
    public:
        SticsPenmanOriginalAuxiliary();
        double getpsychrometricConstant();
        void setpsychrometricConstant(double _psychrometricConstant);
        double getlatentHeat();
        void setlatentHeat(double _latentHeat);
        double getslopeVapourPressure();
        void setslopeVapourPressure(double _slopeVapourPressure);
        double getsaturationDeficit();
        void setsaturationDeficit(double _saturationDeficit);
        double getsaturationVapourPressure();
        void setsaturationVapourPressure(double _saturationVapourPressure);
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
