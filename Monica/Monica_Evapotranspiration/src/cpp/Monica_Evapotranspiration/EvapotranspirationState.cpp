#include "EvapotranspirationState.h"
using namespace Monica_Evapotranspiration;

EvapotranspirationState::EvapotranspirationState() {}

double EvapotranspirationState::getsurface_water_storage() { return this->surface_water_storage; }
std::vector<double> & EvapotranspirationState::getsoil_moisture() { return this->soil_moisture; }

void EvapotranspirationState::setsurface_water_storage(double _surface_water_storage) { this->surface_water_storage = _surface_water_storage; }
void EvapotranspirationState::setsoil_moisture(std::vector<double> const &_soil_moisture){
    this->soil_moisture = _soil_moisture;
}