#include "EvapotranspirationComponent.h"
using namespace Monica_Evapotranspiration;
EvapotranspirationComponent::EvapotranspirationComponent()
{
       
}


double EvapotranspirationComponent::getlatitude(){ return this->latitude; }
double EvapotranspirationComponent::getreference_albedo(){ return this->reference_albedo; }
double EvapotranspirationComponent::getheight_nn(){ return this->height_nn; }
double EvapotranspirationComponent::getsaturation_beta(){ return this->saturation_beta; }
double EvapotranspirationComponent::getstomata_conductance_alpha(){ return this->stomata_conductance_alpha; }
int EvapotranspirationComponent::getcarboxylation_pathway(){ return this->carboxylation_pathway; }
double EvapotranspirationComponent::getlatent_heat_of_vaporization(){ return this->latent_heat_of_vaporization; }
double EvapotranspirationComponent::getevaporation_zeta(){ return this->evaporation_zeta; }
double EvapotranspirationComponent::getmaximum_evaporation_impact_depth(){ return this->maximum_evaporation_impact_depth; }
int EvapotranspirationComponent::getevaporation_reduction_method(){ return this->evaporation_reduction_method; }
double EvapotranspirationComponent::getxsa_critical_soil_moisture(){ return this->xsa_critical_soil_moisture; }
int EvapotranspirationComponent::getno_of_soil_layers(){ return this->no_of_soil_layers; }
int EvapotranspirationComponent::getno_of_soil_moisture_layers(){ return this->no_of_soil_moisture_layers; }
std::vector<double> & EvapotranspirationComponent::getlayer_thickness(){ return this->layer_thickness; }
std::vector<double> & EvapotranspirationComponent::getpermanent_wilting_point(){ return this->permanent_wilting_point; }
std::vector<double> & EvapotranspirationComponent::getfield_capacity(){ return this->field_capacity; }
double EvapotranspirationComponent::getinitial_moisture_of_fc(){ return this->initial_moisture_of_fc; }

void EvapotranspirationComponent::setlatitude(double _latitude)
{
    _Radiation.setlatitude(_latitude);
}
void EvapotranspirationComponent::setreference_albedo(double _reference_albedo)
{
    _NetRadiation.setreference_albedo(_reference_albedo);
}
void EvapotranspirationComponent::setheight_nn(double _height_nn)
{
    _NetRadiation.setheight_nn(_height_nn);
    _ReferenceEvapotranspiration.setheight_nn(_height_nn);
}
void EvapotranspirationComponent::setsaturation_beta(double _saturation_beta)
{
    _StomataResistance.setsaturation_beta(_saturation_beta);
}
void EvapotranspirationComponent::setstomata_conductance_alpha(double _stomata_conductance_alpha)
{
    _StomataResistance.setstomata_conductance_alpha(_stomata_conductance_alpha);
}
void EvapotranspirationComponent::setcarboxylation_pathway(int _carboxylation_pathway)
{
    _StomataResistance.setcarboxylation_pathway(_carboxylation_pathway);
}
void EvapotranspirationComponent::setlatent_heat_of_vaporization(double _latent_heat_of_vaporization)
{
    _ReferenceEvapotranspiration.setlatent_heat_of_vaporization(_latent_heat_of_vaporization);
}
void EvapotranspirationComponent::setevaporation_zeta(double _evaporation_zeta)
{
    _ActualEvapotranspiration.setevaporation_zeta(_evaporation_zeta);
}
void EvapotranspirationComponent::setmaximum_evaporation_impact_depth(double _maximum_evaporation_impact_depth)
{
    _ActualEvapotranspiration.setmaximum_evaporation_impact_depth(_maximum_evaporation_impact_depth);
}
void EvapotranspirationComponent::setevaporation_reduction_method(int _evaporation_reduction_method)
{
    _ActualEvapotranspiration.setevaporation_reduction_method(_evaporation_reduction_method);
}
void EvapotranspirationComponent::setxsa_critical_soil_moisture(double _xsa_critical_soil_moisture)
{
    _ActualEvapotranspiration.setxsa_critical_soil_moisture(_xsa_critical_soil_moisture);
}
void EvapotranspirationComponent::setno_of_soil_layers(int _no_of_soil_layers)
{
    _ActualEvapotranspiration.setno_of_soil_layers(_no_of_soil_layers);
}
void EvapotranspirationComponent::setno_of_soil_moisture_layers(int _no_of_soil_moisture_layers)
{
    _ActualEvapotranspiration.setno_of_soil_moisture_layers(_no_of_soil_moisture_layers);
}
void EvapotranspirationComponent::setlayer_thickness(const std::vector<double> & _layer_thickness)
{
    _ActualEvapotranspiration.setlayer_thickness(_layer_thickness);
}
void EvapotranspirationComponent::setpermanent_wilting_point(const std::vector<double> & _permanent_wilting_point)
{
    _ActualEvapotranspiration.setpermanent_wilting_point(_permanent_wilting_point);
}
void EvapotranspirationComponent::setfield_capacity(const std::vector<double> & _field_capacity)
{
    _ActualEvapotranspiration.setfield_capacity(_field_capacity);
}
void EvapotranspirationComponent::setinitial_moisture_of_fc(double _initial_moisture_of_fc)
{
    _ActualEvapotranspiration.setinitial_moisture_of_fc(_initial_moisture_of_fc);
}
void EvapotranspirationComponent::Calculate_Model(EvapotranspirationState &s, EvapotranspirationState &s1, EvapotranspirationRate &r, EvapotranspirationAuxiliary &a, EvapotranspirationExogenous &ex)
{
    _Radiation.Calculate_Model(s, s1, r, a, ex);
    _SaturatedVaporPressure.Calculate_Model(s, s1, r, a, ex);
    a.setinternal_vapor_pressure(a.getvapor_pressure());
    _UseExtVaporPressure.Calculate_Model(s, s1, r, a, ex);
    _NetRadiation.Calculate_Model(s, s1, r, a, ex);
    _SaturationVaporPressureDeficit.Calculate_Model(s, s1, r, a, ex);
    _StomataResistance.Calculate_Model(s, s1, r, a, ex);
    a.setcalculated_stomata_resistance(a.getstomata_resistance());
    _CalcStomataResistance.Calculate_Model(s, s1, r, a, ex);
    _ReferenceEvapotranspiration.Calculate_Model(s, s1, r, a, ex);
    a.setinternal_et0(a.getreference_evapotranspiration());
    _UseExtET0.Calculate_Model(s, s1, r, a, ex);
    a.setreference_evapotranspiration(a.getet0());
    _PotentialEvapotranspiration.Calculate_Model(s, s1, r, a, ex);
    _ActualEvapotranspiration.Calculate_Model(s, s1, r, a, ex);
}
EvapotranspirationComponent::EvapotranspirationComponent(EvapotranspirationComponent& toCopy)
{
    latitude = toCopy.getlatitude();
    reference_albedo = toCopy.getreference_albedo();
    height_nn = toCopy.getheight_nn();
    saturation_beta = toCopy.getsaturation_beta();
    stomata_conductance_alpha = toCopy.getstomata_conductance_alpha();
    carboxylation_pathway = toCopy.getcarboxylation_pathway();
    latent_heat_of_vaporization = toCopy.getlatent_heat_of_vaporization();
    evaporation_zeta = toCopy.getevaporation_zeta();
    maximum_evaporation_impact_depth = toCopy.getmaximum_evaporation_impact_depth();
    evaporation_reduction_method = toCopy.getevaporation_reduction_method();
    xsa_critical_soil_moisture = toCopy.getxsa_critical_soil_moisture();
    no_of_soil_layers = toCopy.getno_of_soil_layers();
    no_of_soil_moisture_layers = toCopy.getno_of_soil_moisture_layers();
    for (int i = 0; i < no_of_soil_moisture_layers; i++)
{
    layer_thickness[i] = toCopy.getlayer_thickness()[i];
}

    for (int i = 0; i < no_of_soil_moisture_layers; i++)
{
    permanent_wilting_point[i] = toCopy.getpermanent_wilting_point()[i];
}

    for (int i = 0; i < no_of_soil_moisture_layers; i++)
{
    field_capacity[i] = toCopy.getfield_capacity()[i];
}

    initial_moisture_of_fc = toCopy.getinitial_moisture_of_fc();
}


void EvapotranspirationComponent::Init(EvapotranspirationState &s, EvapotranspirationState &s1, EvapotranspirationRate &r, EvapotranspirationAuxiliary &a, EvapotranspirationExogenous &ex)
{
    _ActualEvapotranspiration.Init(s, s1, r, a, ex);
}
