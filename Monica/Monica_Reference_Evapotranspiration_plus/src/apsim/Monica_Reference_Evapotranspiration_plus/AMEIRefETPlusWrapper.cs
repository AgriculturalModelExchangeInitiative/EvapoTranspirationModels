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
///  This class encapsulates the AMEIRefETPlusComponent
/// </summary>
[Serializable]
[PresenterName("UserInterface.Presenters.PropertyPresenter")]
[ViewName("UserInterface.Views.PropertyView")]
[ValidParent(ParentType = typeof(Zone))]
class AMEIRefETPlusWrapper :  Model
{
    [Link] Clock clock = null;
    //[Link] Weather weather = null; // other links

    private AMEIRefETPlusState s;
    private AMEIRefETPlusState s1;
    private AMEIRefETPlusRate r;
    private AMEIRefETPlusAuxiliary a;
    private AMEIRefETPlusExogenous ex;
    private AMEIRefETPlusComponent ameirefetplusComponent;

    /// <summary>
    ///  The constructor of the Wrapper of the AMEIRefETPlusComponent
    /// </summary>
    public AMEIRefETPlusWrapper()
    {
        s = new AMEIRefETPlusState();
        s1 = new AMEIRefETPlusState();
        r = new AMEIRefETPlusRate();
        a = new AMEIRefETPlusAuxiliary();
        ex = new AMEIRefETPlusExogenous();
        ameirefetplusComponent = new AMEIRefETPlusComponent();
    }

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
    ///  The Constructor copy of the wrapper of the AMEIRefETPlusComponent
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
    public AMEIRefETPlusWrapper(AMEIRefETPlusWrapper toCopy, bool copyAll) 
    {
        s = (toCopy.s != null) ? new AMEIRefETPlusState(toCopy.s, copyAll) : null;
        r = (toCopy.r != null) ? new AMEIRefETPlusRate(toCopy.r, copyAll) : null;
        a = (toCopy.a != null) ? new AMEIRefETPlusAuxiliary(toCopy.a, copyAll) : null;
        ex = (toCopy.ex != null) ? new AMEIRefETPlusExogenous(toCopy.ex, copyAll) : null;
        if (copyAll)
        {
            ameirefetplusComponent = (toCopy.ameirefetplusComponent != null) ? new AMEIRefETPlusComponent(toCopy.ameirefetplusComponent) : null;
        }
    }

    /// <summary>
    ///  The Initialization method of the wrapper of the AMEIRefETPlusComponent
    /// </summary>
    public void Init(){
        setExogenous();
        loadParameters();
        ameirefetplusComponent.Init(s, s1, r, a, ex);
    }

    /// <summary>
    ///  Load parameters of the wrapper of the AMEIRefETPlusComponent
    /// </summary>
    private void loadParameters()
    {
        ameirefetplusComponent.latitude = 0; 
        ameirefetplusComponent.reference_albedo = 0; 
        ameirefetplusComponent.height_nn = 0; 
        ameirefetplusComponent.latent_heat_of_vaporization = 0; 
    }

    /// <summary>
    ///  Set exogenous variables of the wrapper of the AMEIRefETPlusComponent
    /// </summary>
    private void setExogenous()
    {
        ex.global_radiation = null; // To be modified
        ex.julian_day = null; // To be modified
        ex.sunshine_hours = null; // To be modified
        ex.max_air_temperature = null; // To be modified
        ex.min_air_temperature = null; // To be modified
        ex.relative_humidity = null; // To be modified
        ex.mean_air_temperature = null; // To be modified
        ex.wind_speed = null; // To be modified
        ex.wind_speed_height = null; // To be modified
    }

    [EventSubscribe("Crop2MLProcess")]
    public void CalculateModel(object sender, EventArgs e)
    {
        if (clock.Today == clock.StartDate)
        {
            Init();
        }
        setExogenous();
        ameirefetplusComponent.CalculateModel(s,s1, r, a, ex);
    }

}