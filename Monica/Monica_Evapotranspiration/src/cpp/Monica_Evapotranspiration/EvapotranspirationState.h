#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include<vector>
#include<string>
namespace Monica_Evapotranspiration {
class EvapotranspirationState
{
    private:
        double surface_water_storage ;
        std::vector<double> soil_moisture ;
    public:
        EvapotranspirationState();
        double getsurface_water_storage();
        void setsurface_water_storage(double _surface_water_storage);
        std::vector<double> & getsoil_moisture();
        void setsoil_moisture(const std::vector<double> &  _soil_moisture);

};
}
