#include "AMEIRefETPlusComponent.h"
using namespace Monica_Reference_Evapotranspiration_plus;
AMEIRefETPlusComponent::AMEIRefETPlusComponent()
{
       
}


double AMEIRefETPlusComponent::getlatitude(){ return this->latitude; }
double AMEIRefETPlusComponent::getreference_albedo(){ return this->reference_albedo; }
double AMEIRefETPlusComponent::getheight_nn(){ return this->height_nn; }
double AMEIRefETPlusComponent::getlatent_heat_of_vaporization(){ return this->latent_heat_of_vaporization; }

void AMEIRefETPlusComponent::setlatitude(double _latitude)
{
    _Radiation.setlatitude(_latitude);
}
void AMEIRefETPlusComponent::setreference_albedo(double _reference_albedo)
{
    _NetRadiation.setreference_albedo(_reference_albedo);
}
void AMEIRefETPlusComponent::setheight_nn(double _height_nn)
{
    _NetRadiation.setheight_nn(_height_nn);
    _ReferenceEvapotranspiration.setheight_nn(_height_nn);
}
void AMEIRefETPlusComponent::setlatent_heat_of_vaporization(double _latent_heat_of_vaporization)
{
    _ReferenceEvapotranspiration.setlatent_heat_of_vaporization(_latent_heat_of_vaporization);
}
void AMEIRefETPlusComponent::Calculate_Model(AMEIRefETPlusState &s, AMEIRefETPlusState &s1, AMEIRefETPlusRate &r, AMEIRefETPlusAuxiliary &a, AMEIRefETPlusExogenous &ex)
{
    _Radiation.Calculate_Model(s, s1, r, a, ex);
    _SaturatedVaporPressure.Calculate_Model(s, s1, r, a, ex);
    _NetRadiation.Calculate_Model(s, s1, r, a, ex);
    _SaturationVaporPressureDeficit.Calculate_Model(s, s1, r, a, ex);
    _ReferenceEvapotranspiration.Calculate_Model(s, s1, r, a, ex);
}
AMEIRefETPlusComponent::AMEIRefETPlusComponent(AMEIRefETPlusComponent& toCopy)
{
    latitude = toCopy.getlatitude();
    reference_albedo = toCopy.getreference_albedo();
    height_nn = toCopy.getheight_nn();
    latent_heat_of_vaporization = toCopy.getlatent_heat_of_vaporization();
}