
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
using SiriusQualitySticsPriestleyTaylor.DomainClass;
namespace SiriusQualitySticsPriestleyTaylor.Strategies
{
    public class EquilibriumEvaporation : IStrategySiriusQualitySticsPriestleyTaylor
    {
        public EquilibriumEvaporation()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            mo0_0.Parameters=_parameters0_0;

            //Inputs
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary);
            pd1.PropertyName = "slopeVapourPressure";
            pd1.PropertyType = (SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.slopeVapourPressure).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.slopeVapourPressure);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary);
            pd2.PropertyName = "psychrometricConstant";
            pd2.PropertyType = (SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.psychrometricConstant).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.psychrometricConstant);
            _inputs0_0.Add(pd2);
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary);
            pd3.PropertyName = "netRadiationEquivalentEvaporation";
            pd3.PropertyType = (SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.netRadiationEquivalentEvaporation).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.netRadiationEquivalentEvaporation);
            _inputs0_0.Add(pd3);
            mo0_0.Inputs=_inputs0_0;

            //Outputs
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd4 = new PropertyDescription();
            pd4.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary);
            pd4.PropertyName = "equilibriumEvaporation";
            pd4.PropertyType = (SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.equilibriumEvaporation).ValueType.TypeForCurrentValue;
            pd4.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.equilibriumEvaporation);
            _outputs0_0.Add(pd4);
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
            get { return "Equilibrium evaporation, in mm d-1, the radiative part of the Penman partition taken alone: eeq = delt / (delt + gamma) * Rn, the last line of the STICS function calceeq (utilities/climate/calceeq.f90 l. 38). It is the evaporation that a large, wet, uniform surface would sustain if the air passing over it were in equilibrium with it, so that the aerodynamic term vanishes; Priestley and Taylor observed that real evaporation from such a surface exceeds it by a roughly constant factor, which is the alpha applied downstream. The net radiation entering here is already a water depth, so no division by a latent heat occurs in this component. Because gamma is built from a fixed atmospheric pressure and delt from the mean daily temperature alone, this output depends on the weather only through temperature and global radiation: no humidity, no wind." ;}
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
            return new List<Type>() {  typeof(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState),  typeof(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState), typeof(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate), typeof(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary), typeof(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous)};
        }

        // Getter and setters for the value of the parameters of the strategy. The actual parameters are stored into the ModelingOptionsManager of the strategy.


        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {
        }

        public string TestPostConditions(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s1,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate r,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary a,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.equilibriumEvaporation.CurrentValue=a.equilibriumEvaporation;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r4 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.equilibriumEvaporation);
                if(r4.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.equilibriumEvaporation.ValueType)){prc.AddCondition(r4);}
                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "SiriusQuality.SticsPriestleyTaylor, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s1,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate r,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary a,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.slopeVapourPressure.CurrentValue=a.slopeVapourPressure;
                SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.psychrometricConstant.CurrentValue=a.psychrometricConstant;
                SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.netRadiationEquivalentEvaporation.CurrentValue=a.netRadiationEquivalentEvaporation;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.slopeVapourPressure);
                if(r1.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.slopeVapourPressure.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.psychrometricConstant);
                if(r2.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.psychrometricConstant.ValueType)){prc.AddCondition(r2);}
                RangeBasedCondition r3 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.netRadiationEquivalentEvaporation);
                if(r3.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.netRadiationEquivalentEvaporation.ValueType)){prc.AddCondition(r3);}
                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in strategy " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "SiriusQuality.SticsPriestleyTaylor, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s1,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate r,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary a,SiriusQualitySticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SiriusQualitySticsPriestleyTaylor, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        
    /// <summary>
    /// Constructor of the EquilibriumEvaporation component")
    /// </summary>  
    public EquilibriumEvaporation() { }
    
        public void  CalculateModel(SticsPriestleyTaylorState s, SticsPriestleyTaylorState s1, SticsPriestleyTaylorRate r, SticsPriestleyTaylorAuxiliary a, SticsPriestleyTaylorExogenous ex)
        {
            //- Name: EquilibriumEvaporation -Version: 1.0, -Time step: 1
            //- Description:
    //            * Title: Equilibrium evaporation
    //            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    //            * Reference: Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, 81-92; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 38 (val = delt / (delt + gamma) * rnet)
    //            * Institution: INRAE
    //            * ExtendedDescription: Equilibrium evaporation, in mm d-1, the radiative part of the Penman partition taken alone: eeq = delt / (delt + gamma) * Rn, the last line of the STICS function calceeq (utilities/climate/calceeq.f90 l. 38). It is the evaporation that a large, wet, uniform surface would sustain if the air passing over it were in equilibrium with it, so that the aerodynamic term vanishes; Priestley and Taylor observed that real evaporation from such a surface exceeds it by a roughly constant factor, which is the alpha applied downstream. The net radiation entering here is already a water depth, so no division by a latent heat occurs in this component. Because gamma is built from a fixed atmospheric pressure and delt from the mean daily temperature alone, this output depends on the weather only through temperature and global radiation: no humidity, no wind.
    //            * ShortDescription: Equilibrium evaporation, the radiative part of the Penman partition, as the STICS function calceeq computes it.
            //- inputs:
    //            * name: slopeVapourPressure
    //                          ** description : slope of the saturation vapour pressure curve; STICS delt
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
    //            * name: netRadiationEquivalentEvaporation
    //                          ** description : net radiation as a water depth; STICS rnet
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** min : -10
    //                          ** max : 30
    //                          ** default : 1.9238
    //                          ** unit : mm d-1
    //                          ** uri : https://github.com/SticsRPacks
            //- outputs:
    //            * name: equilibriumEvaporation
    //                          ** description : equilibrium evaporation; STICS eeq
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : auxiliary
    //                          ** min : -10
    //                          ** max : 30
    //                          ** unit : mm d-1
    //                          ** uri : https://github.com/SticsRPacks
            double slopeVapourPressure = a.slopeVapourPressure;
            double psychrometricConstant = a.psychrometricConstant;
            double netRadiationEquivalentEvaporation = a.netRadiationEquivalentEvaporation;
            double equilibriumEvaporation;
            equilibriumEvaporation = equilibrium_from_intermediates(slopeVapourPressure, psychrometricConstant, netRadiationEquivalentEvaporation);
            a.equilibriumEvaporation= equilibriumEvaporation;
        }
        public static double equilibrium_from_intermediates(double slope, double psychrometric_constant, double net_radiation)
        {
            double res_cyml;
            res_cyml = slope / (slope + psychrometric_constant) * net_radiation;
            return res_cyml;
        }
    }
}