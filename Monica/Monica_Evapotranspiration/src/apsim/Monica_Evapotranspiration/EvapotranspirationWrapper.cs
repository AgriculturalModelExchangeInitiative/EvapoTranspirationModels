using APSIM.Shared.Utilities;
using Models.Climate;
using Models.Core;
using Models.Interfaces;
using Models.PMF;
using Models.Soils;
using Models.Surface;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Models.Crop2ML;

/// <summary>
///  This class encapsulates the EvapotranspirationComponent
/// </summary>
[Serializable]
[PresenterName("UserInterface.Presenters.PropertyPresenter")]
[ViewName("UserInterface.Views.PropertyView")]
[ValidParent(ParentType = typeof(Zone))]
class EvapotranspirationWrapper :  Model
{
    [Link] Clock clock = null;
    //[Link] Weather weather = null; // other links

    private EvapotranspirationState s;
    private EvapotranspirationState s1;
    private EvapotranspirationRate r;
    private EvapotranspirationAuxiliary a;
    private EvapotranspirationExogenous ex;
    private EvapotranspirationComponent evapotranspirationComponent;

    /// <summary>
    ///  The constructor of the Wrapper of the EvapotranspirationComponent
    /// </summary>
    public EvapotranspirationWrapper()
    {
        s = new EvapotranspirationState();
        s1 = new EvapotranspirationState();
        r = new EvapotranspirationRate();
        a = new EvapotranspirationAuxiliary();
        ex = new EvapotranspirationExogenous();
        evapotranspirationComponent = new EvapotranspirationComponent();
    }

    /// <summary>
    ///  The get method of the Simulates a virtual layer that contains the surface water output variable
    /// </summary>
    [Description("Simulates a virtual layer that contains the surface water")]
    [Units("mm")]
    public double surface_water_storage{ get { return s.surface_water_storage;}} 
     

    /// <summary>
    ///  The get method of the soil moisture array output variable
    /// </summary>
    [Description("soil moisture array")]
    [Units("m3/m3")]
    public double[] soil_moisture{ get { return s.soil_moisture;}} 
     

    /// <summary>
    ///  The get method of the declination output variable
    /// </summary>
    [Description("declination")]
    [Units("degree")]
    public double declination{ get { return a.declination;}} 
     

    /// <summary>
    ///  The get method of the astronomic_daylength output variable
    /// </summary>
    [Description("astronomic_daylength")]
    [Units("h")]
    public double astronomic_daylength{ get { return a.astronomic_daylength;}} 
     

    /// <summary>
    ///  The get method of the effective_daylength output variable
    /// </summary>
    [Description("effective_daylength")]
    [Units("h")]
    public double effective_daylength{ get { return a.effective_daylength;}} 
     

    /// <summary>
    ///  The get method of the photoperiodic_daylength output variable
    /// </summary>
    [Description("photoperiodic_daylength")]
    [Units("h")]
    public double photoperiodic_daylength{ get { return a.photoperiodic_daylength;}} 
     

    /// <summary>
    ///  The get method of the global radiation: the input global_radiation if > 0, otherwise estimated from sunshine_hours and extraterrestrial radiation output variable
    /// </summary>
    [Description("global radiation: the input global_radiation if > 0, otherwise estimated from sunshine_hours and extraterrestrial radiation")]
    [Units("MJ/m2")]
    public double actual_global_radiation{ get { return a.actual_global_radiation;}} 
     

    /// <summary>
    ///  The get method of the extraterrestrial_radiation output variable
    /// </summary>
    [Description("extraterrestrial_radiation")]
    [Units("MJ/m2")]
    public double extraterrestrial_radiation{ get { return a.extraterrestrial_radiation;}} 
     

    /// <summary>
    ///  The get method of the clear_day_radiation output variable
    /// </summary>
    [Description("clear_day_radiation")]
    [Units("J/m2")]
    public double clear_day_radiation{ get { return a.clear_day_radiation;}} 
     

    /// <summary>
    ///  The get method of the overcast_day_radiation output variable
    /// </summary>
    [Description("overcast_day_radiation")]
    [Units("J/m2")]
    public double overcast_day_radiation{ get { return a.overcast_day_radiation;}} 
     

    /// <summary>
    ///  The get method of the phot_act_radiation_mean output variable
    /// </summary>
    [Description("phot_act_radiation_mean")]
    [Units("J/m2")]
    public double phot_act_radiation_mean{ get { return a.phot_act_radiation_mean;}} 
     

    /// <summary>
    ///  The get method of the reference evapotranspiration (ET0) output variable
    /// </summary>
    [Description("reference evapotranspiration (ET0)")]
    [Units("mm")]
    public double reference_evapotranspiration{ get { return a.reference_evapotranspiration;}} 
     

    /// <summary>
    ///  The get method of the the potential evapotranspiration output variable
    /// </summary>
    [Description("the potential evapotranspiration")]
    [Units("mm")]
    public double potential_evapotranspiration{ get { return a.potential_evapotranspiration;}} 
     

    /// <summary>
    ///  The get method of the water evaporated from the surface water storage output variable
    /// </summary>
    [Description("water evaporated from the surface water storage")]
    [Units("mm")]
    public double evaporated_from_surface{ get { return a.evaporated_from_surface;}} 
     

    /// <summary>
    ///  The get method of the actual evaporation output variable
    /// </summary>
    [Description("actual evaporation")]
    [Units("mm")]
    public double actual_evaporation{ get { return a.actual_evaporation;}} 
     

    /// <summary>
    ///  The get method of the actual transpiration output variable
    /// </summary>
    [Description("actual transpiration")]
    [Units("mm")]
    public double actual_transpiration{ get { return a.actual_transpiration;}} 
     

    /// <summary>
    ///  The get method of the actual evapotranspiration output variable
    /// </summary>
    [Description("actual evapotranspiration")]
    [Units("mm")]
    public double actual_evapotranspiration{ get { return a.actual_evapotranspiration;}} 
     

    /// <summary>
    ///  The get method of the evaporation array output variable
    /// </summary>
    [Description("evaporation array")]
    [Units("mm")]
    public double[] evaporation{ get { return a.evaporation;}} 
     

    /// <summary>
    ///  The get method of the transpiration array output variable
    /// </summary>
    [Description("transpiration array")]
    [Units("mm")]
    public double[] transpiration{ get { return a.transpiration;}} 
     

    /// <summary>
    ///  The get method of the evapotranspiration array output variable
    /// </summary>
    [Description("evapotranspiration array")]
    [Units("mm")]
    public double[] evapotranspiration{ get { return a.evapotranspiration;}} 
     

    /// <summary>
    ///  The Constructor copy of the wrapper of the EvapotranspirationComponent
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
    public EvapotranspirationWrapper(EvapotranspirationWrapper toCopy, bool copyAll) 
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

    /// <summary>
    ///  The Initialization method of the wrapper of the EvapotranspirationComponent
    /// </summary>
    public void Init(){
        setExogenous();
        loadParameters();
        evapotranspirationComponent.Init(s, s1, r, a, ex);
    }

    /// <summary>
    ///  Load parameters of the wrapper of the EvapotranspirationComponent
    /// </summary>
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

    /// <summary>
    ///  Set exogenous variables of the wrapper of the EvapotranspirationComponent
    /// </summary>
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

    [EventSubscribe("Crop2MLProcess")]
    public void CalculateModel(object sender, EventArgs e)
    {
        if (clock.Today == clock.StartDate)
        {
            Init();
        }
        setExogenous();
        evapotranspirationComponent.CalculateModel(s,s1, r, a, ex);
    }

}