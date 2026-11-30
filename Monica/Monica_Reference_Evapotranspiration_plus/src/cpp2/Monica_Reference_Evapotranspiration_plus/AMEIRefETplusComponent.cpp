#include "AMEIRefETplusComponent.h"
using namespace Monica_Reference_Evapotranspiration_plus;
AMEIRefETplusComponent::AMEIRefETplusComponent()
{
       
}


double AMEIRefETplusComponent::getlatitude(){ return this->latitude; }
double AMEIRefETplusComponent::getreference_albedo(){ return this->reference_albedo; }
double AMEIRefETplusComponent::getheight_nn(){ return this->height_nn; }
double AMEIRefETplusComponent::getlatent_heat_of_vaporization(){ return this->latent_heat_of_vaporization; }

void AMEIRefETplusComponent::setlatitude(double _latitude)
{
    _Radiation.setlatitude(_latitude);
}
void AMEIRefETplusComponent::setreference_albedo(double _reference_albedo)
{
    _NetRadiation.setreference_albedo(_reference_albedo);
}
void AMEIRefETplusComponent::setheight_nn(double _height_nn)
{
    _NetRadiation.setheight_nn(_height_nn);
    _ReferenceEvapotranspiration.setheight_nn(_height_nn);
}
void AMEIRefETplusComponent::setlatent_heat_of_vaporization(double _latent_heat_of_vaporization)
{
    _ReferenceEvapotranspiration.setlatent_heat_of_vaporization(_latent_heat_of_vaporization);
}
void AMEIRefETplusComponent::Calculate_Model(AMEIRefETplusState &s, AMEIRefETplusState &s1, AMEIRefETplusRate &r, AMEIRefETplusAuxiliary &a, AMEIRefETplusExogenous &ex)
{
    _Radiation.Calculate_Model(s, s1, r, a, ex);
    _SaturatedVaporPressure.Calculate_Model(s, s1, r, a, ex);
    _NetRadiation.Calculate_Model(s, s1, r, a, ex);
    _SaturationVaporPressureDeficit.Calculate_Model(s, s1, r, a, ex);
    _ReferenceEvapotranspiration.Calculate_Model(s, s1, r, a, ex);
}
AMEIRefETplusComponent::AMEIRefETplusComponent(AMEIRefETplusComponent& toCopy)
{
    latitude = toCopy.getlatitude();
    reference_albedo = toCopy.getreference_albedo();
    height_nn = toCopy.getheight_nn();
    latent_heat_of_vaporization = toCopy.getlatent_heat_of_vaporization();
}