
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
using SiriusQualitySticsPriestleyTaylorStd.DomainClass;
namespace SiriusQualitySticsPriestleyTaylorStd.Strategies
{
    public class EquilibriumEvaporation : IStrategySiriusQualitySticsPriestleyTaylorStd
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
            pd1.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd1.PropertyName = "slopeVapourPressure";
            pd1.PropertyType = (SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.slopeVapourPressure).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.slopeVapourPressure);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd2.PropertyName = "psychrometricConstant";
            pd2.PropertyType = (SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant);
            _inputs0_0.Add(pd2);
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd3.PropertyName = "netRadiationEquivalentEvaporation";
            pd3.PropertyType = (SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiationEquivalentEvaporation).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiationEquivalentEvaporation);
            _inputs0_0.Add(pd3);
            mo0_0.Inputs=_inputs0_0;

            //Outputs
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd4 = new PropertyDescription();
            pd4.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd4.PropertyName = "equilibriumEvaporation";
            pd4.PropertyType = (SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.equilibriumEvaporation).ValueType.TypeForCurrentValue;
            pd4.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.equilibriumEvaporation);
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
            return new List<Type>() {  typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState),  typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState), typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate), typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary), typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous)};
        }

        // Getter and setters for the value of the parameters of the strategy. The actual parameters are stored into the ModelingOptionsManager of the strategy.


        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {
        }

        public string TestPostConditions(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.equilibriumEvaporation.CurrentValue=a.equilibriumEvaporation;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r4 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.equilibriumEvaporation);
                if(r4.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.equilibriumEvaporation.ValueType)){prc.AddCondition(r4);}
                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "SiriusQuality.SticsPriestleyTaylorStd, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.slopeVapourPressure.CurrentValue=a.slopeVapourPressure;
                SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant.CurrentValue=a.psychrometricConstant;
                SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiationEquivalentEvaporation.CurrentValue=a.netRadiationEquivalentEvaporation;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.slopeVapourPressure);
                if(r1.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.slopeVapourPressure.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant);
                if(r2.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant.ValueType)){prc.AddCondition(r2);}
                RangeBasedCondition r3 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiationEquivalentEvaporation);
                if(r3.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiationEquivalentEvaporation.ValueType)){prc.AddCondition(r3);}
                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in strategy " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "SiriusQuality.SticsPriestleyTaylorStd, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SiriusQualitySticsPriestleyTaylorStd, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        
    /// <summary>
    /// Constructor of the EquilibriumEvaporation component")
    /// </summary>  
    public EquilibriumEvaporation() { }
    
        public void  CalculateModel(SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStdAuxiliary a, SticsPriestleyTaylorStdExogenous ex)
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