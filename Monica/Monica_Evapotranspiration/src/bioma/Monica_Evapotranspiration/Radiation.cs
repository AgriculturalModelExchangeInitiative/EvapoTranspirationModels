
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using CRA.ModelLayer.MetadataTypes;
using CRA.ModelLayer.Core;
using CRA.ModelLayer.Strategy;
using System.Reflection;
using VarInfo=CRA.ModelLayer.Core.VarInfo;
using Preconditions=CRA.ModelLayer.Core.Preconditions;
using CRA.AgroManagement;       
using Evapotranspiration.DomainClass;
namespace Evapotranspiration.Strategies
{
    public class Radiation : IStrategyEvapotranspiration
    {
        public Radiation()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            VarInfo v1 = new VarInfo();
            v1.DefaultValue = 0;
            v1.Description = "latitude";
            v1.Id = 0;
            v1.MaxValue = 90;
            v1.MinValue = -90;
            v1.Name = "latitude";
            v1.Size = 1;
            v1.Units = "degree";
            v1.URL = "";
            v1.VarType = CRA.ModelLayer.Core.VarInfo.Type.PARAMETER;
            v1.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
            _parameters0_0.Add(v1);
            mo0_0.Parameters=_parameters0_0;

            //Inputs
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(Evapotranspiration.DomainClass.EvapotranspirationExogenous);
            pd1.PropertyName = "global_radiation";
            pd1.PropertyType = (Evapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.global_radiation).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(Evapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.global_radiation);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(Evapotranspiration.DomainClass.EvapotranspirationExogenous);
            pd2.PropertyName = "julian_day";
            pd2.PropertyType = (Evapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.julian_day).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(Evapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.julian_day);
            _inputs0_0.Add(pd2);
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(Evapotranspiration.DomainClass.EvapotranspirationExogenous);
            pd3.PropertyName = "sunshine_hours";
            pd3.PropertyType = (Evapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.sunshine_hours).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(Evapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.sunshine_hours);
            _inputs0_0.Add(pd3);
            mo0_0.Inputs=_inputs0_0;

            //Outputs
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd4 = new PropertyDescription();
            pd4.DomainClassType = typeof(Evapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd4.PropertyName = "declination";
            pd4.PropertyType = (Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.declination).ValueType.TypeForCurrentValue;
            pd4.PropertyVarInfo =(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.declination);
            _outputs0_0.Add(pd4);
            mo0_0.Outputs=_outputs0_0;PropertyDescription pd5 = new PropertyDescription();
            pd5.DomainClassType = typeof(Evapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd5.PropertyName = "astronomic_daylength";
            pd5.PropertyType = (Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.astronomic_daylength).ValueType.TypeForCurrentValue;
            pd5.PropertyVarInfo =(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.astronomic_daylength);
            _outputs0_0.Add(pd5);
            mo0_0.Outputs=_outputs0_0;PropertyDescription pd6 = new PropertyDescription();
            pd6.DomainClassType = typeof(Evapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd6.PropertyName = "effective_daylength";
            pd6.PropertyType = (Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.effective_daylength).ValueType.TypeForCurrentValue;
            pd6.PropertyVarInfo =(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.effective_daylength);
            _outputs0_0.Add(pd6);
            mo0_0.Outputs=_outputs0_0;PropertyDescription pd7 = new PropertyDescription();
            pd7.DomainClassType = typeof(Evapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd7.PropertyName = "photoperiodic_daylength";
            pd7.PropertyType = (Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.photoperiodic_daylength).ValueType.TypeForCurrentValue;
            pd7.PropertyVarInfo =(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.photoperiodic_daylength);
            _outputs0_0.Add(pd7);
            mo0_0.Outputs=_outputs0_0;PropertyDescription pd8 = new PropertyDescription();
            pd8.DomainClassType = typeof(Evapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd8.PropertyName = "actual_global_radiation";
            pd8.PropertyType = (Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_global_radiation).ValueType.TypeForCurrentValue;
            pd8.PropertyVarInfo =(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_global_radiation);
            _outputs0_0.Add(pd8);
            mo0_0.Outputs=_outputs0_0;PropertyDescription pd9 = new PropertyDescription();
            pd9.DomainClassType = typeof(Evapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd9.PropertyName = "extraterrestrial_radiation";
            pd9.PropertyType = (Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.extraterrestrial_radiation).ValueType.TypeForCurrentValue;
            pd9.PropertyVarInfo =(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.extraterrestrial_radiation);
            _outputs0_0.Add(pd9);
            mo0_0.Outputs=_outputs0_0;PropertyDescription pd10 = new PropertyDescription();
            pd10.DomainClassType = typeof(Evapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd10.PropertyName = "clear_day_radiation";
            pd10.PropertyType = (Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.clear_day_radiation).ValueType.TypeForCurrentValue;
            pd10.PropertyVarInfo =(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.clear_day_radiation);
            _outputs0_0.Add(pd10);
            mo0_0.Outputs=_outputs0_0;PropertyDescription pd11 = new PropertyDescription();
            pd11.DomainClassType = typeof(Evapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd11.PropertyName = "overcast_day_radiation";
            pd11.PropertyType = (Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.overcast_day_radiation).ValueType.TypeForCurrentValue;
            pd11.PropertyVarInfo =(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.overcast_day_radiation);
            _outputs0_0.Add(pd11);
            mo0_0.Outputs=_outputs0_0;PropertyDescription pd12 = new PropertyDescription();
            pd12.DomainClassType = typeof(Evapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd12.PropertyName = "phot_act_radiation_mean";
            pd12.PropertyType = (Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.phot_act_radiation_mean).ValueType.TypeForCurrentValue;
            pd12.PropertyVarInfo =(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.phot_act_radiation_mean);
            _outputs0_0.Add(pd12);
            mo0_0.Outputs=_outputs0_0;
            //Associated strategies
            List<string> lAssStrat0_0 = new List<string>();
            mo0_0.AssociatedStrategies = lAssStrat0_0;
            //Adding the modeling options to the modeling options manager
            _modellingOptionsManager = new ModellingOptionsManager(mo0_0);
            SetStaticParametersVarInfoDefinitions();
            SetPublisherData();

        }

        public string Description
        {
            get { return "        " ;}
        }

        public string URL
        {
            get { return "" ;}
        }

        public string Domain
        {
            get { return "";}
        }

        public string ModelType
        {
            get { return "";}
        }

        public bool IsContext
        {
            get { return false;}
        }

        public IList<int> TimeStep
        {
            get
            {
                IList<int> ts = new List<int>();
                return ts;
            }
        }

        private  PublisherData _pd;
        public PublisherData PublisherData
        {
            get { return _pd;} 
        }

        private  void SetPublisherData()
        {
            _pd = new CRA.ModelLayer.MetadataTypes.PublisherData();
            _pd.Add("Creator", "Claas Nendel (transcription into Crop2ML by Michael Berg-Mohnicke)");
            _pd.Add("Date", "");
            _pd.Add("Publisher", "ZALF e.V. "); 
        }

        private ModellingOptionsManager _modellingOptionsManager;
        public ModellingOptionsManager ModellingOptionsManager
        {
            get { return _modellingOptionsManager; } 
        }

        public IEnumerable<Type> GetStrategyDomainClassesTypes()
        {
            return new List<Type>() {  typeof(Evapotranspiration.DomainClass.EvapotranspirationState),  typeof(Evapotranspiration.DomainClass.EvapotranspirationState), typeof(Evapotranspiration.DomainClass.EvapotranspirationRate), typeof(Evapotranspiration.DomainClass.EvapotranspirationAuxiliary), typeof(Evapotranspiration.DomainClass.EvapotranspirationExogenous)};
        }

        // Getter and setters for the value of the parameters of the strategy. The actual parameters are stored into the ModelingOptionsManager of the strategy.

        public double latitude
        {
            get { 
                VarInfo vi= _modellingOptionsManager.GetParameterByName("latitude");
                if (vi != null && vi.CurrentValue!=null) return (double)vi.CurrentValue ;
                else throw new Exception("Parameter 'latitude' not found (or found null) in strategy 'Radiation'");
            } set {
                VarInfo vi = _modellingOptionsManager.GetParameterByName("latitude");
                if (vi != null)  vi.CurrentValue=value;
                else throw new Exception("Parameter 'latitude' not found in strategy 'Radiation'");
            }
        }

        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {

            latitudeVarInfo.Name = "latitude";
            latitudeVarInfo.Description = "latitude";
            latitudeVarInfo.MaxValue = 90;
            latitudeVarInfo.MinValue = -90;
            latitudeVarInfo.DefaultValue = 0;
            latitudeVarInfo.Units = "degree";
            latitudeVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
        }

        private static VarInfo _latitudeVarInfo = new VarInfo();
        public static VarInfo latitudeVarInfo
        {
            get { return _latitudeVarInfo;} 
        }

        public string TestPostConditions(Evapotranspiration.DomainClass.EvapotranspirationState s,Evapotranspiration.DomainClass.EvapotranspirationState s1,Evapotranspiration.DomainClass.EvapotranspirationRate r,Evapotranspiration.DomainClass.EvapotranspirationAuxiliary a,Evapotranspiration.DomainClass.EvapotranspirationExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.declination.CurrentValue=a.declination;
                Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.astronomic_daylength.CurrentValue=a.astronomic_daylength;
                Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.effective_daylength.CurrentValue=a.effective_daylength;
                Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.photoperiodic_daylength.CurrentValue=a.photoperiodic_daylength;
                Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_global_radiation.CurrentValue=a.actual_global_radiation;
                Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.extraterrestrial_radiation.CurrentValue=a.extraterrestrial_radiation;
                Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.clear_day_radiation.CurrentValue=a.clear_day_radiation;
                Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.overcast_day_radiation.CurrentValue=a.overcast_day_radiation;
                Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.phot_act_radiation_mean.CurrentValue=a.phot_act_radiation_mean;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r5 = new RangeBasedCondition(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.declination);
                if(r5.ApplicableVarInfoValueTypes.Contains( Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.declination.ValueType)){prc.AddCondition(r5);}
                RangeBasedCondition r6 = new RangeBasedCondition(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.astronomic_daylength);
                if(r6.ApplicableVarInfoValueTypes.Contains( Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.astronomic_daylength.ValueType)){prc.AddCondition(r6);}
                RangeBasedCondition r7 = new RangeBasedCondition(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.effective_daylength);
                if(r7.ApplicableVarInfoValueTypes.Contains( Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.effective_daylength.ValueType)){prc.AddCondition(r7);}
                RangeBasedCondition r8 = new RangeBasedCondition(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.photoperiodic_daylength);
                if(r8.ApplicableVarInfoValueTypes.Contains( Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.photoperiodic_daylength.ValueType)){prc.AddCondition(r8);}
                RangeBasedCondition r9 = new RangeBasedCondition(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_global_radiation);
                if(r9.ApplicableVarInfoValueTypes.Contains( Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_global_radiation.ValueType)){prc.AddCondition(r9);}
                RangeBasedCondition r10 = new RangeBasedCondition(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.extraterrestrial_radiation);
                if(r10.ApplicableVarInfoValueTypes.Contains( Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.extraterrestrial_radiation.ValueType)){prc.AddCondition(r10);}
                RangeBasedCondition r11 = new RangeBasedCondition(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.clear_day_radiation);
                if(r11.ApplicableVarInfoValueTypes.Contains( Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.clear_day_radiation.ValueType)){prc.AddCondition(r11);}
                RangeBasedCondition r12 = new RangeBasedCondition(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.overcast_day_radiation);
                if(r12.ApplicableVarInfoValueTypes.Contains( Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.overcast_day_radiation.ValueType)){prc.AddCondition(r12);}
                RangeBasedCondition r13 = new RangeBasedCondition(Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.phot_act_radiation_mean);
                if(r13.ApplicableVarInfoValueTypes.Contains( Evapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.phot_act_radiation_mean.ValueType)){prc.AddCondition(r13);}
                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = ".Evapotranspiration, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(Evapotranspiration.DomainClass.EvapotranspirationState s,Evapotranspiration.DomainClass.EvapotranspirationState s1,Evapotranspiration.DomainClass.EvapotranspirationRate r,Evapotranspiration.DomainClass.EvapotranspirationAuxiliary a,Evapotranspiration.DomainClass.EvapotranspirationExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                Evapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.global_radiation.CurrentValue=ex.global_radiation;
                Evapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.julian_day.CurrentValue=ex.julian_day;
                Evapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.sunshine_hours.CurrentValue=ex.sunshine_hours;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(Evapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.global_radiation);
                if(r1.ApplicableVarInfoValueTypes.Contains( Evapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.global_radiation.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(Evapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.julian_day);
                if(r2.ApplicableVarInfoValueTypes.Contains( Evapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.julian_day.ValueType)){prc.AddCondition(r2);}
                RangeBasedCondition r3 = new RangeBasedCondition(Evapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.sunshine_hours);
                if(r3.ApplicableVarInfoValueTypes.Contains( Evapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.sunshine_hours.ValueType)){prc.AddCondition(r3);}
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("latitude")));
                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in strategy " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = ".Evapotranspiration, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(Evapotranspiration.DomainClass.EvapotranspirationState s,Evapotranspiration.DomainClass.EvapotranspirationState s1,Evapotranspiration.DomainClass.EvapotranspirationRate r,Evapotranspiration.DomainClass.EvapotranspirationAuxiliary a,Evapotranspiration.DomainClass.EvapotranspirationExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component Evapotranspiration, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        private void CalculateModel(Evapotranspiration.DomainClass.EvapotranspirationState s, Evapotranspiration.DomainClass.EvapotranspirationState s1, Evapotranspiration.DomainClass.EvapotranspirationRate r, Evapotranspiration.DomainClass.EvapotranspirationAuxiliary a, Evapotranspiration.DomainClass.EvapotranspirationExogenous ex)
        {
            double global_radiation = ex.global_radiation;
            int julian_day = ex.julian_day;
            double sunshine_hours = ex.sunshine_hours;
            double declination;
            double astronomic_daylength;
            double effective_daylength;
            double photoperiodic_daylength;
            double actual_global_radiation;
            double extraterrestrial_radiation;
            double clear_day_radiation;
            double overcast_day_radiation;
            double phot_act_radiation_mean;
            double decl_sin;
            double decl_cos;
            calc_declinations(latitude, julian_day, out declination, out decl_sin, out decl_cos);
            astronomic_daylength = calc_astronomic_daylength(latitude, julian_day);
            effective_daylength = calc_effective_daylength(latitude, julian_day);
            photoperiodic_daylength = calc_photoperiodic_daylength(latitude, julian_day);
            double arg_phot_act;
            arg_phot_act = Math.Min(1.0, decl_sin / decl_cos * (decl_sin / decl_cos));
            phot_act_radiation_mean = 3600.0 * (decl_sin * astronomic_daylength + (24.0 / Math.PI * decl_cos * Math.Sqrt((1.0 - arg_phot_act))));
            if (phot_act_radiation_mean > 0.0 && astronomic_daylength > 0.0)
            {
                clear_day_radiation = 0.5 * 1300.0 * phot_act_radiation_mean * Math.Exp(-0.14 / (phot_act_radiation_mean / (astronomic_daylength * 3600.0)));
            }
            else
            {
                clear_day_radiation = 0.0;
            }
            overcast_day_radiation = 0.2 * clear_day_radiation;
            double solar_constant;
            solar_constant = 0.082;
            double SC;
            SC = 24.0 * 60.0 / Math.PI * solar_constant * (1.0 + (0.033 * Math.Cos(2.0 * Math.PI * julian_day / 365.0)));
            double solar_angle;
            solar_angle = -Math.Tan((latitude * Math.PI / 180.0)) * Math.Tan(declination * Math.PI / 180.0);
            solar_angle = bound(-1.0, solar_angle, 1.0);
            double sunset_solar_angle;
            sunset_solar_angle = Math.Acos(solar_angle);
            extraterrestrial_radiation = SC * (sunset_solar_angle * decl_sin + (decl_cos * Math.Sin(sunset_solar_angle)));
            if (global_radiation > 0.0)
            {
                actual_global_radiation = global_radiation;
            }
            else if ( astronomic_daylength > 0.0)
            {
                actual_global_radiation = extraterrestrial_radiation * (0.19 + (0.55 * sunshine_hours / astronomic_daylength));
            }
            else
            {
                actual_global_radiation = 0.0;
            }
            a.declination= declination;
            a.astronomic_daylength= astronomic_daylength;
            a.effective_daylength= effective_daylength;
            a.photoperiodic_daylength= photoperiodic_daylength;
            a.actual_global_radiation= actual_global_radiation;
            a.extraterrestrial_radiation= extraterrestrial_radiation;
            a.clear_day_radiation= clear_day_radiation;
            a.overcast_day_radiation= overcast_day_radiation;
            a.phot_act_radiation_mean= phot_act_radiation_mean;
        }
        public static double bound(double lower, double value, double upper)
        {
            if (value < lower)
            {
                return lower;
            }
            if (value > upper)
            {
                return upper;
            }
            return value;
        }
        public static void  calc_declinations(double latitude, int julian_day)
        {
            declination = -23.4 * Math.Cos(2.0 * Math.PI * ((julian_day + 10.0) / 365.0));
            decl_sin = Math.Sin(declination * Math.PI / 180.0) * Math.Sin(latitude * Math.PI / 180.0);
            decl_cos = Math.Cos(declination * Math.PI / 180.0) * Math.Cos(latitude * Math.PI / 180.0);
        }
        public static double calc_astronomic_daylength(double latitude, int julian_day)
        {
            double declination;
            double decl_sin;
            double decl_cos;
            calc_declinations(latitude, julian_day, out declination, out decl_sin, out decl_cos);
            double astro_daylength;
            astro_daylength = decl_sin / decl_cos;
            astro_daylength = bound(-1.0, astro_daylength, 1.0);
            double astronomic_daylength;
            astronomic_daylength = 12.0 * (Math.PI + (2.0 * Math.Asin(astro_daylength))) / Math.PI;
            return astronomic_daylength;
        }
        public static double calc_effective_daylength(double latitude, int julian_day)
        {
            double declination;
            double decl_sin;
            double decl_cos;
            calc_declinations(latitude, julian_day, out declination, out decl_sin, out decl_cos);
            double eff_daylength;
            eff_daylength = (-Math.Sin((8.0 * Math.PI / 180.0)) + decl_sin) / decl_cos;
            eff_daylength = bound(-1.0, eff_daylength, 1.0);
            double effective_daylength;
            effective_daylength = 12.0 * (Math.PI + (2.0 * Math.Asin(eff_daylength))) / Math.PI;
            return effective_daylength;
        }
        public static double calc_photoperiodic_daylength(double latitude, int julian_day)
        {
            double declination;
            double decl_sin;
            double decl_cos;
            calc_declinations(latitude, julian_day, out declination, out decl_sin, out decl_cos);
            double photo_daylength;
            photo_daylength = (-Math.Sin((-6.0 * Math.PI / 180.0)) + decl_sin) / decl_cos;
            photo_daylength = bound(-1.0, photo_daylength, 1.0);
            double photoperiodic_daylength;
            photoperiodic_daylength = 12.0 * (Math.PI + (2.0 * Math.Asin(photo_daylength))) / Math.PI;
            return photoperiodic_daylength;
        }
    }
}