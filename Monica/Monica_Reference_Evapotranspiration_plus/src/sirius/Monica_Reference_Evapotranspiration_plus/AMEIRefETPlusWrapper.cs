using System;
using System.Collections.Generic;
using System.Linq;
using SQCrop2ML_AMEIRefETPlus.DomainClass;
using SQCrop2ML_AMEIRefETPlus.Strategies;

namespace SiriusModel.Model.AMEIRefETPlus
{
    class AMEIRefETPlusWrapper :  UniverseLink
    {
        private AMEIRefETPlusState s;
        private AMEIRefETPlusState s1;
        private AMEIRefETPlusRate r;
        private AMEIRefETPlusAuxiliary a;
        private AMEIRefETPlusExogenous ex;
        private AMEIRefETPlusComponent ameirefetplusComponent;

        public AMEIRefETPlusWrapper(Universe universe) : base(universe)
        {
            s = new AMEIRefETPlusState();
            r = new AMEIRefETPlusRate();
            a = new AMEIRefETPlusAuxiliary();
            ex = new AMEIRefETPlusExogenous();
            ameirefetplusComponent = new AMEIRefETPlus();
            loadParameters();
        }

        public double declination{ get { return a.declination;}} 
     
        public double astronomic_daylength{ get { return a.astronomic_daylength;}} 
     
        public double effective_daylength{ get { return a.effective_daylength;}} 
     
        public double photoperiodic_daylength{ get { return a.photoperiodic_daylength;}} 
     
        public double actual_global_radiation{ get { return a.actual_global_radiation;}} 
     
        public double clear_day_radiation{ get { return a.clear_day_radiation;}} 
     
        public double overcast_day_radiation{ get { return a.overcast_day_radiation;}} 
     
        public double phot_act_radiation_mean{ get { return a.phot_act_radiation_mean;}} 
     
        public double reference_evapotranspiration{ get { return a.reference_evapotranspiration;}} 
     

        public AMEIRefETPlusWrapper(Universe universe, AMEIRefETPlusWrapper toCopy, bool copyAll) : base(universe)
        {
            s = (toCopy.s != null) ? new AMEIRefETPlusState(toCopy.s, copyAll) : null;
            r = (toCopy.r != null) ? new AMEIRefETPlusRate(toCopy.r, copyAll) : null;
            a = (toCopy.a != null) ? new AMEIRefETPlusAuxiliary(toCopy.a, copyAll) : null;
            ex = (toCopy.ex != null) ? new AMEIRefETPlusExogenous(toCopy.ex, copyAll) : null;
            if (copyAll)
            {
                ameirefetplusComponent = (toCopy.ameirefetplusComponent != null) ? new AMEIRefETPlus(toCopy.ameirefetplusComponent) : null;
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

        public void EstimateAMEIRefETPlus(double stomata_resistance, double global_radiation, int julian_day, double sunshine_hours, double max_air_temperature, double min_air_temperature, double relative_humidity, double mean_air_temperature, double wind_speed, double wind_speed_height)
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

}