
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
using SiriusQualitySticsPenman.DomainClass;
namespace SiriusQualitySticsPenman.Strategies
{
    public class PenmanPotentialET : IStrategySiriusQualitySticsPenman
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
            pd1.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd1.PropertyName = "netRadiation";
            pd1.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netRadiation).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netRadiation);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd2.PropertyName = "latentHeat";
            pd2.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.latentHeat).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.latentHeat);
            _inputs0_0.Add(pd2);
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd3.PropertyName = "slopeVapourPressure";
            pd3.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.slopeVapourPressure).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.slopeVapourPressure);
            _inputs0_0.Add(pd3);
            PropertyDescription pd4 = new PropertyDescription();
            pd4.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd4.PropertyName = "psychrometricConstant";
            pd4.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.psychrometricConstant).ValueType.TypeForCurrentValue;
            pd4.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.psychrometricConstant);
            _inputs0_0.Add(pd4);
            PropertyDescription pd5 = new PropertyDescription();
            pd5.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd5.PropertyName = "saturationDeficit";
            pd5.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationDeficit).ValueType.TypeForCurrentValue;
            pd5.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationDeficit);
            _inputs0_0.Add(pd5);
            PropertyDescription pd6 = new PropertyDescription();
            pd6.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous);
            pd6.PropertyName = "windSpeed";
            pd6.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.windSpeed).ValueType.TypeForCurrentValue;
            pd6.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.windSpeed);
            _inputs0_0.Add(pd6);
            mo0_0.Inputs=_inputs0_0;

            //Outputs
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd7 = new PropertyDescription();
            pd7.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanRate);
            pd7.PropertyName = "potentialEvapotranspiration";
            pd7.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanRateVarInfo.potentialEvapotranspiration).ValueType.TypeForCurrentValue;
            pd7.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanRateVarInfo.potentialEvapotranspiration);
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
            return new List<Type>() {  typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanState),  typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanState), typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanRate), typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary), typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous)};
        }

        // Getter and setters for the value of the parameters of the strategy. The actual parameters are stored into the ModelingOptionsManager of the strategy.


        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {
        }

        public string TestPostConditions(SiriusQualitySticsPenman.DomainClass.SticsPenmanState s,SiriusQualitySticsPenman.DomainClass.SticsPenmanState s1,SiriusQualitySticsPenman.DomainClass.SticsPenmanRate r,SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary a,SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SiriusQualitySticsPenman.DomainClass.SticsPenmanRateVarInfo.potentialEvapotranspiration.CurrentValue=r.potentialEvapotranspiration;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r7 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanRateVarInfo.potentialEvapotranspiration);
                if(r7.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanRateVarInfo.potentialEvapotranspiration.ValueType)){prc.AddCondition(r7);}
                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "SiriusQuality.SticsPenman, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SiriusQualitySticsPenman.DomainClass.SticsPenmanState s,SiriusQualitySticsPenman.DomainClass.SticsPenmanState s1,SiriusQualitySticsPenman.DomainClass.SticsPenmanRate r,SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary a,SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netRadiation.CurrentValue=a.netRadiation;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.latentHeat.CurrentValue=a.latentHeat;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.slopeVapourPressure.CurrentValue=a.slopeVapourPressure;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.psychrometricConstant.CurrentValue=a.psychrometricConstant;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationDeficit.CurrentValue=a.saturationDeficit;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.windSpeed.CurrentValue=ex.windSpeed;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netRadiation);
                if(r1.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netRadiation.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.latentHeat);
                if(r2.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.latentHeat.ValueType)){prc.AddCondition(r2);}
                RangeBasedCondition r3 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.slopeVapourPressure);
                if(r3.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.slopeVapourPressure.ValueType)){prc.AddCondition(r3);}
                RangeBasedCondition r4 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.psychrometricConstant);
                if(r4.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.psychrometricConstant.ValueType)){prc.AddCondition(r4);}
                RangeBasedCondition r5 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationDeficit);
                if(r5.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationDeficit.ValueType)){prc.AddCondition(r5);}
                RangeBasedCondition r6 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.windSpeed);
                if(r6.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.windSpeed.ValueType)){prc.AddCondition(r6);}
                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in strategy " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "SiriusQuality.SticsPenman, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SiriusQualitySticsPenman.DomainClass.SticsPenmanState s,SiriusQualitySticsPenman.DomainClass.SticsPenmanState s1,SiriusQualitySticsPenman.DomainClass.SticsPenmanRate r,SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary a,SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SiriusQualitySticsPenman, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        
    /// <summary>
    /// Constructor of the PenmanPotentialET component")
    /// </summary>  
    public PenmanPotentialET() { }
    
        public void  CalculateModel(SticsPenmanState s, SticsPenmanState s1, SticsPenmanRate r, SticsPenmanAuxiliary a, SticsPenmanExogenous ex)
        {
            //- Name: PenmanPotentialET -Version: 1.0, -Time step: 1
            //- Description:
    //            * Title: Penman potential evapotranspiration
    //            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    //            * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 71 (etpp) and l. 73 (clamp to 0)
    //            * Institution: INRAE
    //            * ExtendedDescription: Potential evapotranspiration after Penman (1948), in mm d-1, as the sum of a radiative and an aerodynamic term weighted by delt / (delt + gamma), then floored at zero (utilities/climate/calpenman.f90 l. 71 and l. 73). STICS keeps the classical Penman wind function 0.26 * (1 + 0.54 * u2) of the 1948 paper rather than the FAO-56 form 900 / (T + 273) * u2, and introduces no surface resistance: this is a potential evaporative demand, not a reference-crop ET0, and neither plant height, nor LAI, nor canopy resistance enters it. STICS names the result etpp and documents it as Potential evapotranspiration as given by Penman formula. The wind speed is used at whatever height it was measured; STICS applies no logarithmic height correction in this path, although the variable it reads is named tvent2m. The floor at zero is reached on cold overcast days when the Brunt longwave loss exceeds the absorbed shortwave. ALPHA does not appear in this formulation, so the three protocol ALPHA levels give identical results for this module. AgMIP ET2 module code STPXXX.
    //            * ShortDescription: Penman potential evapotranspiration, the STICS P_codeetp = 2 path, floored at zero. AgMIP ET2 module code STPXXX.
            //- inputs:
    //            * name: netRadiation
    //                          ** description : net radiation; STICS rnetpen, protocol NETRAD
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** min : -20
    //                          ** max : 40
    //                          ** default : 2.2186
    //                          ** unit : MJ m-2 d-1
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: latentHeat
    //                          ** description : latent heat of vaporisation; STICS L
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** min : 2
    //                          ** max : 3
    //                          ** default : 2.4655
    //                          ** unit : MJ kg-1
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: slopeVapourPressure
    //                          ** description : slope of the saturation vapour pressure curve; STICS deltat
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 100
    //                          ** default : 1.0975
    //                          ** unit : mbar degC-1
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: psychrometricConstant
    //                          ** description : psychrometric constant; STICS gamma
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 1
    //                          ** default : 0.65
    //                          ** unit : mbar degC-1
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: saturationDeficit
    //                          ** description : saturation vapour pressure deficit; STICS dsat
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 100
    //                          ** default : 7.0375
    //                          ** unit : mbar
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: windSpeed
    //                          ** description : wind speed at 2 m; STICS tvent2m, protocol WIND (there in km d-1, divide by 86.4). See the package README on which height STICS actually passes here
    //                          ** inputtype : variable
    //                          ** variablecategory : exogenous
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 50
    //                          ** default : 2.0
    //                          ** unit : m s-1
    //                          ** uri : https://github.com/SticsRPacks
            //- outputs:
    //            * name: potentialEvapotranspiration
    //                          ** description : Penman potential evapotranspiration; STICS etpp
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : rate
    //                          ** min : 0
    //                          ** max : 30
    //                          ** unit : mm d-1
    //                          ** uri : https://github.com/SticsRPacks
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
            res_cyml = net_radiation / latent_heat * slope / (slope + psychrometric_constant) + (psychrometric_constant / (slope + psychrometric_constant) * (0.26 * (1.0 + (0.54 * wind_speed))) * saturation_deficit);
            res_cyml = Math.Max(res_cyml, 0.0);
            return res_cyml;
        }
    }
}