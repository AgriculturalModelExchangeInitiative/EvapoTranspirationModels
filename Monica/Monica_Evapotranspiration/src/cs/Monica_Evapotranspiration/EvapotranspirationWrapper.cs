using System;
using System.Collections.Generic;
using System.Linq;
class EvapotranspirationWrapper
{
    private EvapotranspirationState s;
    private EvapotranspirationState s1;
    private EvapotranspirationRate r;
    private EvapotranspirationAuxiliary a;
    private EvapotranspirationExogenous ex;
    private EvapotranspirationComponent evapotranspirationComponent;

    public EvapotranspirationWrapper()
    {
        s = new EvapotranspirationState();
        r = new EvapotranspirationRate();
        a = new EvapotranspirationAuxiliary();
        ex = new EvapotranspirationExogenous();
        evapotranspirationComponent = new EvapotranspirationComponent();
        loadParameters();
    }

        double latitude;
    double reference_albedo;
    double height_nn;
    double saturation_beta;
    double stomata_conductance_alpha;
    int carboxylation_pathway;
    double latent_heat_of_vaporization;
    double evaporation_zeta;
    double maximum_evaporation_impact_depth;
    int evaporation_reduction_method;
    double xsa_critical_soil_moisture;
    int no_of_soil_layers;
    int no_of_soil_moisture_layers;
    double[] layer_thickness =  new double [100];
    double[] permanent_wilting_point =  new double [100];
    double[] field_capacity =  new double [100];
    double initial_moisture_of_fc;

    public double surface_water_storage{ get { return s.surface_water_storage;}} 
     
    public double[] soil_moisture{ get { return s.soil_moisture;}} 
     
    public double declination{ get { return a.declination;}} 
     
    public double astronomic_daylength{ get { return a.astronomic_daylength;}} 
     
    public double effective_daylength{ get { return a.effective_daylength;}} 
     
    public double photoperiodic_daylength{ get { return a.photoperiodic_daylength;}} 
     
    public double actual_global_radiation{ get { return a.actual_global_radiation;}} 
     
    public double extraterrestrial_radiation{ get { return a.extraterrestrial_radiation;}} 
     
    public double clear_day_radiation{ get { return a.clear_day_radiation;}} 
     
    public double overcast_day_radiation{ get { return a.overcast_day_radiation;}} 
     
    public double phot_act_radiation_mean{ get { return a.phot_act_radiation_mean;}} 
     
    public double reference_evapotranspiration{ get { return a.reference_evapotranspiration;}} 
     
    public double potential_evapotranspiration{ get { return a.potential_evapotranspiration;}} 
     
    public double evaporated_from_surface{ get { return a.evaporated_from_surface;}} 
     
    public double actual_evaporation{ get { return a.actual_evaporation;}} 
     
    public double actual_transpiration{ get { return a.actual_transpiration;}} 
     
    public double actual_evapotranspiration{ get { return a.actual_evapotranspiration;}} 
     
    public double[] evaporation{ get { return a.evaporation;}} 
     
    public double[] transpiration{ get { return a.transpiration;}} 
     
    public double[] evapotranspiration{ get { return a.evapotranspiration;}} 
     

    public EvapotranspirationWrapper(EvapotranspirationWrapper toCopy, bool copyAll) : this()
    {
        s = (toCopy.s != null) ? new EvapotranspirationState(toCopy.s, copyAll) : null;
        r = (toCopy.r != null) ? new EvapotranspirationRate(toCopy.r, copyAll) : null;
        a = (toCopy.a != null) ? new EvapotranspirationAuxiliary(toCopy.a, copyAll) : null;
        ex = (toCopy.ex != null) ? new EvapotranspirationExogenous(toCopy.ex, copyAll) : null;
        if (copyAll)
        {
            evapotranspirationComponent = (toCopy.evapotranspirationComponent != null) ? new EvapotranspirationComponent(toCopy.evapotranspirationComponent) : null;
        }
    }

    public void Init(){
        setExogenous();
        loadParameters();
        evapotranspirationComponent.Init(s, s1, r, a, ex);
    }

    private void loadParameters()
    {
        evapotranspirationComponent.latitude = 0; 
        evapotranspirationComponent.reference_albedo = 0; 
        evapotranspirationComponent.height_nn = 0; 
        evapotranspirationComponent.saturation_beta = 2.5; 
        evapotranspirationComponent.stomata_conductance_alpha = 40; 
        evapotranspirationComponent.carboxylation_pathway = 0; 
        evapotranspirationComponent.latent_heat_of_vaporization = 0; 
        evapotranspirationComponent.evaporation_zeta = 40; 
        evapotranspirationComponent.maximum_evaporation_impact_depth = 5; 
        evapotranspirationComponent.evaporation_reduction_method = 1; 
        evapotranspirationComponent.xsa_critical_soil_moisture = 0.1; 
        evapotranspirationComponent.no_of_soil_layers = 20; 
        evapotranspirationComponent.no_of_soil_moisture_layers = 21; 
        evapotranspirationComponent.layer_thickness = null; // To be modified
        evapotranspirationComponent.permanent_wilting_point = null; // To be modified
        evapotranspirationComponent.field_capacity = null; // To be modified
        evapotranspirationComponent.initial_moisture_of_fc = 1; 
    }

    private void setExogenous()
    {
        ex.global_radiation = null; // To be modified
        ex.julian_day = null; // To be modified
        ex.sunshine_hours = null; // To be modified
        ex.max_air_temperature = null; // To be modified
        ex.min_air_temperature = null; // To be modified
        ex.relative_humidity = null; // To be modified
        ex.atmospheric_co2_concentration = null; // To be modified
        ex.mean_air_temperature = null; // To be modified
        ex.wind_speed = null; // To be modified
        ex.wind_speed_height = null; // To be modified
        ex.kc_factor = null; // To be modified
        ex.developmental_stage = null; // To be modified
        ex.crop_remaining_evapotranspiration = null; // To be modified
        ex.has_snow_cover = null; // To be modified
        ex.crop_transpiration = null; // To be modified
        ex.crop_evaporated_from_intercepted = null; // To be modified
        ex.percentage_soil_coverage = null; // To be modified
    }

    public void EstimateEvapotranspiration(bool use_external_vapor_pressure, double external_vapor_pressure, bool calc_stomata_resistance, double fixed_stomata_resistance, double gross_photosynthesis_reference_mol, bool use_external_et0, double external_et0, double internal_vapor_pressure, double internal_et0, double calculated_stomata_resistance, double global_radiation, int julian_day, double sunshine_hours, double max_air_temperature, double min_air_temperature, double relative_humidity, double atmospheric_co2_concentration, double mean_air_temperature, double wind_speed, double wind_speed_height, double kc_factor, int developmental_stage, double crop_remaining_evapotranspiration, bool has_snow_cover, double[] crop_transpiration, double crop_evaporated_from_intercepted, double percentage_soil_coverage)
    {
        a.use_external_vapor_pressure = use_external_vapor_pressure;
        a.external_vapor_pressure = external_vapor_pressure;
        a.calc_stomata_resistance = calc_stomata_resistance;
        a.fixed_stomata_resistance = fixed_stomata_resistance;
        a.gross_photosynthesis_reference_mol = gross_photosynthesis_reference_mol;
        a.use_external_et0 = use_external_et0;
        a.external_et0 = external_et0;
        a.internal_vapor_pressure = internal_vapor_pressure;
        a.internal_et0 = internal_et0;
        a.calculated_stomata_resistance = calculated_stomata_resistance;
        ex.global_radiation = global_radiation;
        ex.julian_day = julian_day;
        ex.sunshine_hours = sunshine_hours;
        ex.max_air_temperature = max_air_temperature;
        ex.min_air_temperature = min_air_temperature;
        ex.relative_humidity = relative_humidity;
        ex.atmospheric_co2_concentration = atmospheric_co2_concentration;
        ex.mean_air_temperature = mean_air_temperature;
        ex.wind_speed = wind_speed;
        ex.wind_speed_height = wind_speed_height;
        ex.kc_factor = kc_factor;
        ex.developmental_stage = developmental_stage;
        ex.crop_remaining_evapotranspiration = crop_remaining_evapotranspiration;
        ex.has_snow_cover = has_snow_cover;
        ex.crop_transpiration = crop_transpiration;
        ex.crop_evaporated_from_intercepted = crop_evaporated_from_intercepted;
        ex.percentage_soil_coverage = percentage_soil_coverage;
        evapotranspirationComponent.CalculateModel(s,s1, r, a, ex);
    }

}