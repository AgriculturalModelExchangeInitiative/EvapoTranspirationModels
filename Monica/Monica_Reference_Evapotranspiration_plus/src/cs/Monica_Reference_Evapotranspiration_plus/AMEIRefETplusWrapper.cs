using System;
using System.Collections.Generic;
using System.Linq;
class AMEIRefETplusWrapper
{
    private AMEIRefETplusState s;
    private AMEIRefETplusState s1;
    private AMEIRefETplusRate r;
    private AMEIRefETplusAuxiliary a;
    private AMEIRefETplusExogenous ex;
    private AMEIRefETplusComponent ameirefetplusComponent;

    public AMEIRefETplusWrapper()
    {
        s = new AMEIRefETplusState();
        r = new AMEIRefETplusRate();
        a = new AMEIRefETplusAuxiliary();
        ex = new AMEIRefETplusExogenous();
        ameirefetplusComponent = new AMEIRefETplusComponent();
        loadParameters();
    }

        double latitude;
    double reference_albedo;
    double height_nn;
    double latent_heat_of_vaporization;

    public double declination{ get { return a.declination;}} 
     
    public double astronomic_daylength{ get { return a.astronomic_daylength;}} 
     
    public double effective_daylength{ get { return a.effective_daylength;}} 
     
    public double photoperiodic_daylength{ get { return a.photoperiodic_daylength;}} 
     
    public double actual_global_radiation{ get { return a.actual_global_radiation;}} 
     
    public double clear_day_radiation{ get { return a.clear_day_radiation;}} 
     
    public double overcast_day_radiation{ get { return a.overcast_day_radiation;}} 
     
    public double phot_act_radiation_mean{ get { return a.phot_act_radiation_mean;}} 
     
    public double reference_evapotranspiration{ get { return a.reference_evapotranspiration;}} 
     

    public AMEIRefETplusWrapper(AMEIRefETplusWrapper toCopy, bool copyAll) : this()
    {
        s = (toCopy.s != null) ? new AMEIRefETplusState(toCopy.s, copyAll) : null;
        r = (toCopy.r != null) ? new AMEIRefETplusRate(toCopy.r, copyAll) : null;
        a = (toCopy.a != null) ? new AMEIRefETplusAuxiliary(toCopy.a, copyAll) : null;
        ex = (toCopy.ex != null) ? new AMEIRefETplusExogenous(toCopy.ex, copyAll) : null;
        if (copyAll)
        {
            ameirefetplusComponent = (toCopy.ameirefetplusComponent != null) ? new AMEIRefETplusComponent(toCopy.ameirefetplusComponent) : null;
        }
    }

    public void Init(){
        setExogenous();
        loadParameters();
        ameirefetplusComponent.Init(s, s1, r, a, ex);
    }

    private void loadParameters()
    {
        ameirefetplusComponent.latitude = 0; 
        ameirefetplusComponent.reference_albedo = 0; 
        ameirefetplusComponent.height_nn = 0; 
        ameirefetplusComponent.latent_heat_of_vaporization = 0; 
    }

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

    public void EstimateAMEIRefETplus(double stomata_resistance, double global_radiation, int julian_day, double sunshine_hours, double max_air_temperature, double min_air_temperature, double relative_humidity, double mean_air_temperature, double wind_speed, double wind_speed_height)
    {
        a.stomata_resistance = stomata_resistance;
        ex.global_radiation = global_radiation;
        ex.julian_day = julian_day;
        ex.sunshine_hours = sunshine_hours;
        ex.max_air_temperature = max_air_temperature;
        ex.min_air_temperature = min_air_temperature;
        ex.relative_humidity = relative_humidity;
        ex.mean_air_temperature = mean_air_temperature;
        ex.wind_speed = wind_speed;
        ex.wind_speed_height = wind_speed_height;
        ameirefetplusComponent.CalculateModel(s,s1, r, a, ex);
    }

}