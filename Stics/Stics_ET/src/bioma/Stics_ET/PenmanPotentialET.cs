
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
using SticsPriestleyTaylorStd.DomainClass;
namespace SticsPriestleyTaylorStd.Strategies
{
    public class PenmanPotentialET : IStrategySticsPriestleyTaylorStd
    {
        public PenmanPotentialET()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            mo0_0.Parameters=_parameters0_0;

            //Inputs
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd1.PropertyName = "netRadiation";
            pd1.PropertyType = (SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiation).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiation);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd2.PropertyName = "latentHeat";
            pd2.PropertyType = (SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.latentHeat).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.latentHeat);
            _inputs0_0.Add(pd2);
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd3.PropertyName = "slopeVapourPressure";
            pd3.PropertyType = (SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.slopeVapourPressure).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.slopeVapourPressure);
            _inputs0_0.Add(pd3);
            PropertyDescription pd4 = new PropertyDescription();
            pd4.DomainClassType = typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd4.PropertyName = "psychrometricConstant";
            pd4.PropertyType = (SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant).ValueType.TypeForCurrentValue;
            pd4.PropertyVarInfo =(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant);
            _inputs0_0.Add(pd4);
            PropertyDescription pd5 = new PropertyDescription();
            pd5.DomainClassType = typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd5.PropertyName = "saturationDeficit";
            pd5.PropertyType = (SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.saturationDeficit).ValueType.TypeForCurrentValue;
            pd5.PropertyVarInfo =(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.saturationDeficit);
            _inputs0_0.Add(pd5);
            PropertyDescription pd6 = new PropertyDescription();
            pd6.DomainClassType = typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous);
            pd6.PropertyName = "windSpeed";
            pd6.PropertyType = (SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.windSpeed).ValueType.TypeForCurrentValue;
            pd6.PropertyVarInfo =(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.windSpeed);
            _inputs0_0.Add(pd6);
            mo0_0.Inputs=_inputs0_0;

            //Outputs
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd7 = new PropertyDescription();
            pd7.DomainClassType = typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate);
            pd7.PropertyName = "potentialEvapotranspiration";
            pd7.PropertyType = (SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRateVarInfo.potentialEvapotranspiration).ValueType.TypeForCurrentValue;
            pd7.PropertyVarInfo =(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRateVarInfo.potentialEvapotranspiration);
            _outputs0_0.Add(pd7);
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
            get { return "Potential evapotranspiration after Penman (1948), in mm d-1, as the sum of a radiative and an aerodynamic term weighted by delt / (delt + gamma), then floored at zero (utilities/climate/calpenman.f90 l. 71 and l. 73). STICS keeps the classical Penman wind function 0.26 * (1 + 0.54 * u2) of the 1948 paper rather than the FAO-56 form 900 / (T + 273) * u2, and introduces no surface resistance: this is a potential evaporative demand, not a reference-crop ET0, and neither plant height, nor LAI, nor canopy resistance enters it. STICS names the result etpp and documents it as Potential evapotranspiration as given by Penman formula. The wind speed is used at whatever height it was measured; STICS applies no logarithmic height correction in this path, although the variable it reads is named tvent2m. The floor at zero is reached on cold overcast days when the Brunt longwave loss exceeds the absorbed shortwave. ALPHA does not appear in this formulation, so the three protocol ALPHA levels give identical results for this module. AgMIP ET2 module code STPXXX." ;}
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
            _pd.Add("Creator", "Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)");
            _pd.Add("Date", "");
            _pd.Add("Publisher", "INRAE "); 
        }

        private ModellingOptionsManager _modellingOptionsManager;
        public ModellingOptionsManager ModellingOptionsManager
        {
            get { return _modellingOptionsManager; } 
        }

        public IEnumerable<Type> GetStrategyDomainClassesTypes()
        {
            return new List<Type>() {  typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState),  typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState), typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate), typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary), typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous)};
        }

        // Getter and setters for the value of the parameters of the strategy. The actual parameters are stored into the ModelingOptionsManager of the strategy.


        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {
        }

        public string TestPostConditions(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRateVarInfo.potentialEvapotranspiration.CurrentValue=r.potentialEvapotranspiration;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r7 = new RangeBasedCondition(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRateVarInfo.potentialEvapotranspiration);
                if(r7.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRateVarInfo.potentialEvapotranspiration.ValueType)){prc.AddCondition(r7);}
                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = ".SticsPriestleyTaylorStd, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiation.CurrentValue=a.netRadiation;
                SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.latentHeat.CurrentValue=a.latentHeat;
                SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.slopeVapourPressure.CurrentValue=a.slopeVapourPressure;
                SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant.CurrentValue=a.psychrometricConstant;
                SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.saturationDeficit.CurrentValue=a.saturationDeficit;
                SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.windSpeed.CurrentValue=ex.windSpeed;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiation);
                if(r1.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiation.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.latentHeat);
                if(r2.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.latentHeat.ValueType)){prc.AddCondition(r2);}
                RangeBasedCondition r3 = new RangeBasedCondition(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.slopeVapourPressure);
                if(r3.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.slopeVapourPressure.ValueType)){prc.AddCondition(r3);}
                RangeBasedCondition r4 = new RangeBasedCondition(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant);
                if(r4.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant.ValueType)){prc.AddCondition(r4);}
                RangeBasedCondition r5 = new RangeBasedCondition(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.saturationDeficit);
                if(r5.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.saturationDeficit.ValueType)){prc.AddCondition(r5);}
                RangeBasedCondition r6 = new RangeBasedCondition(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.windSpeed);
                if(r6.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.windSpeed.ValueType)){prc.AddCondition(r6);}
                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in strategy " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = ".SticsPriestleyTaylorStd, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SticsPriestleyTaylorStd, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        private void CalculateModel(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a, SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex)
        {
            double netRadiation = a.netRadiation;
            double latentHeat = a.latentHeat;
            double slopeVapourPressure = a.slopeVapourPressure;
            double psychrometricConstant = a.psychrometricConstant;
            double saturationDeficit = a.saturationDeficit;
            double windSpeed = ex.windSpeed;
            double potentialEvapotranspiration;
            potentialEvapotranspiration = penman_from_intermediates(netRadiation, latentHeat, slopeVapourPressure, psychrometricConstant, saturationDeficit, windSpeed);
            r.potentialEvapotranspiration = potentialEvapotranspiration;
        }
        public static double penman_from_intermediates(double net_radiation, double latent_heat, double slope, double psychrometric_constant, double saturation_deficit, double wind_speed)
        {
            double res_cyml;
            double WIND_FUNCTION_OFFSET = 0.26;
            double WIND_FUNCTION_SLOPE = 0.54;
            res_cyml = net_radiation / latent_heat * slope / (slope + psychrometric_constant) + (psychrometric_constant / (slope + psychrometric_constant) * (WIND_FUNCTION_OFFSET * (1.0 + (WIND_FUNCTION_SLOPE * wind_speed))) * saturation_deficit);
            res_cyml = Math.Max(res_cyml, 0.0);
            return res_cyml;
        }
    }
}