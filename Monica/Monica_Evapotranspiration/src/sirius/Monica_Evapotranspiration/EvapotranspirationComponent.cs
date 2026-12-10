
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

using SiriusQualityEvapotranspiration.DomainClass;
namespace SiriusQualityEvapotranspiration.Strategies
{
    public class EvapotranspirationComponent : IStrategySiriusQualityEvapotranspiration
    {
        public EvapotranspirationComponent()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            VarInfo v1 = new CompositeStrategyVarInfo(_Radiation, "latitude");
            _parameters0_0.Add(v1);
            VarInfo v2 = new CompositeStrategyVarInfo(_NetRadiation, "reference_albedo");
            _parameters0_0.Add(v2);
            VarInfo v3 = new CompositeStrategyVarInfo(_NetRadiation, "height_nn");
            _parameters0_0.Add(v3);
            VarInfo v4 = new CompositeStrategyVarInfo(_ReferenceEvapotranspiration, "height_nn");
            _parameters0_0.Add(v4);
            VarInfo v5 = new CompositeStrategyVarInfo(_StomataResistance, "saturation_beta");
            _parameters0_0.Add(v5);
            VarInfo v6 = new CompositeStrategyVarInfo(_StomataResistance, "stomata_conductance_alpha");
            _parameters0_0.Add(v6);
            VarInfo v7 = new CompositeStrategyVarInfo(_StomataResistance, "carboxylation_pathway");
            _parameters0_0.Add(v7);
            VarInfo v8 = new CompositeStrategyVarInfo(_ReferenceEvapotranspiration, "latent_heat_of_vaporization");
            _parameters0_0.Add(v8);
            VarInfo v9 = new CompositeStrategyVarInfo(_ActualEvapotranspiration, "evaporation_zeta");
            _parameters0_0.Add(v9);
            VarInfo v10 = new CompositeStrategyVarInfo(_ActualEvapotranspiration, "maximum_evaporation_impact_depth");
            _parameters0_0.Add(v10);
            VarInfo v11 = new CompositeStrategyVarInfo(_ActualEvapotranspiration, "evaporation_reduction_method");
            _parameters0_0.Add(v11);
            VarInfo v12 = new CompositeStrategyVarInfo(_ActualEvapotranspiration, "xsa_critical_soil_moisture");
            _parameters0_0.Add(v12);
            VarInfo v13 = new CompositeStrategyVarInfo(_ActualEvapotranspiration, "no_of_soil_layers");
            _parameters0_0.Add(v13);
            VarInfo v14 = new CompositeStrategyVarInfo(_ActualEvapotranspiration, "no_of_soil_moisture_layers");
            _parameters0_0.Add(v14);
            VarInfo v15 = new CompositeStrategyVarInfo(_ActualEvapotranspiration, "layer_thickness");
            _parameters0_0.Add(v15);
            VarInfo v16 = new CompositeStrategyVarInfo(_ActualEvapotranspiration, "permanent_wilting_point");
            _parameters0_0.Add(v16);
            VarInfo v17 = new CompositeStrategyVarInfo(_ActualEvapotranspiration, "field_capacity");
            _parameters0_0.Add(v17);
            VarInfo v18 = new CompositeStrategyVarInfo(_ActualEvapotranspiration, "initial_moisture_of_fc");
            _parameters0_0.Add(v18);
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous);
            pd1.PropertyName = "global_radiation";
            pd1.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.global_radiation).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.global_radiation);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous);
            pd2.PropertyName = "julian_day";
            pd2.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.julian_day).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.julian_day);
            _inputs0_0.Add(pd2);
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous);
            pd3.PropertyName = "sunshine_hours";
            pd3.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.sunshine_hours).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.sunshine_hours);
            _inputs0_0.Add(pd3);
            PropertyDescription pd4 = new PropertyDescription();
            pd4.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous);
            pd4.PropertyName = "max_air_temperature";
            pd4.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.max_air_temperature).ValueType.TypeForCurrentValue;
            pd4.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.max_air_temperature);
            _inputs0_0.Add(pd4);
            PropertyDescription pd5 = new PropertyDescription();
            pd5.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous);
            pd5.PropertyName = "min_air_temperature";
            pd5.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.min_air_temperature).ValueType.TypeForCurrentValue;
            pd5.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.min_air_temperature);
            _inputs0_0.Add(pd5);
            PropertyDescription pd6 = new PropertyDescription();
            pd6.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd6.PropertyName = "use_external_vapor_pressure";
            pd6.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.use_external_vapor_pressure).ValueType.TypeForCurrentValue;
            pd6.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.use_external_vapor_pressure);
            _inputs0_0.Add(pd6);
            PropertyDescription pd7 = new PropertyDescription();
            pd7.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd7.PropertyName = "external_vapor_pressure";
            pd7.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.external_vapor_pressure).ValueType.TypeForCurrentValue;
            pd7.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.external_vapor_pressure);
            _inputs0_0.Add(pd7);
            PropertyDescription pd8 = new PropertyDescription();
            pd8.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous);
            pd8.PropertyName = "relative_humidity";
            pd8.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.relative_humidity).ValueType.TypeForCurrentValue;
            pd8.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.relative_humidity);
            _inputs0_0.Add(pd8);
            PropertyDescription pd9 = new PropertyDescription();
            pd9.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd9.PropertyName = "calc_stomata_resistance";
            pd9.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.calc_stomata_resistance).ValueType.TypeForCurrentValue;
            pd9.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.calc_stomata_resistance);
            _inputs0_0.Add(pd9);
            PropertyDescription pd10 = new PropertyDescription();
            pd10.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd10.PropertyName = "fixed_stomata_resistance";
            pd10.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.fixed_stomata_resistance).ValueType.TypeForCurrentValue;
            pd10.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.fixed_stomata_resistance);
            _inputs0_0.Add(pd10);
            PropertyDescription pd11 = new PropertyDescription();
            pd11.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd11.PropertyName = "gross_photosynthesis_reference_mol";
            pd11.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.gross_photosynthesis_reference_mol).ValueType.TypeForCurrentValue;
            pd11.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.gross_photosynthesis_reference_mol);
            _inputs0_0.Add(pd11);
            PropertyDescription pd12 = new PropertyDescription();
            pd12.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous);
            pd12.PropertyName = "atmospheric_co2_concentration";
            pd12.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.atmospheric_co2_concentration).ValueType.TypeForCurrentValue;
            pd12.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.atmospheric_co2_concentration);
            _inputs0_0.Add(pd12);
            PropertyDescription pd13 = new PropertyDescription();
            pd13.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous);
            pd13.PropertyName = "mean_air_temperature";
            pd13.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.mean_air_temperature).ValueType.TypeForCurrentValue;
            pd13.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.mean_air_temperature);
            _inputs0_0.Add(pd13);
            PropertyDescription pd14 = new PropertyDescription();
            pd14.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous);
            pd14.PropertyName = "wind_speed";
            pd14.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.wind_speed).ValueType.TypeForCurrentValue;
            pd14.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.wind_speed);
            _inputs0_0.Add(pd14);
            PropertyDescription pd15 = new PropertyDescription();
            pd15.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous);
            pd15.PropertyName = "wind_speed_height";
            pd15.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.wind_speed_height).ValueType.TypeForCurrentValue;
            pd15.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.wind_speed_height);
            _inputs0_0.Add(pd15);
            PropertyDescription pd16 = new PropertyDescription();
            pd16.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous);
            pd16.PropertyName = "kc_factor";
            pd16.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.kc_factor).ValueType.TypeForCurrentValue;
            pd16.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.kc_factor);
            _inputs0_0.Add(pd16);
            PropertyDescription pd17 = new PropertyDescription();
            pd17.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous);
            pd17.PropertyName = "developmental_stage";
            pd17.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.developmental_stage).ValueType.TypeForCurrentValue;
            pd17.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.developmental_stage);
            _inputs0_0.Add(pd17);
            PropertyDescription pd18 = new PropertyDescription();
            pd18.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous);
            pd18.PropertyName = "crop_remaining_evapotranspiration";
            pd18.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.crop_remaining_evapotranspiration).ValueType.TypeForCurrentValue;
            pd18.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.crop_remaining_evapotranspiration);
            _inputs0_0.Add(pd18);
            PropertyDescription pd19 = new PropertyDescription();
            pd19.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous);
            pd19.PropertyName = "has_snow_cover";
            pd19.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.has_snow_cover).ValueType.TypeForCurrentValue;
            pd19.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.has_snow_cover);
            _inputs0_0.Add(pd19);
            PropertyDescription pd20 = new PropertyDescription();
            pd20.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous);
            pd20.PropertyName = "crop_transpiration";
            pd20.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.crop_transpiration).ValueType.TypeForCurrentValue;
            pd20.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.crop_transpiration);
            _inputs0_0.Add(pd20);
            PropertyDescription pd21 = new PropertyDescription();
            pd21.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous);
            pd21.PropertyName = "crop_evaporated_from_intercepted";
            pd21.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.crop_evaporated_from_intercepted).ValueType.TypeForCurrentValue;
            pd21.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.crop_evaporated_from_intercepted);
            _inputs0_0.Add(pd21);
            PropertyDescription pd22 = new PropertyDescription();
            pd22.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous);
            pd22.PropertyName = "percentage_soil_coverage";
            pd22.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.percentage_soil_coverage).ValueType.TypeForCurrentValue;
            pd22.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.percentage_soil_coverage);
            _inputs0_0.Add(pd22);
            PropertyDescription pd23 = new PropertyDescription();
            pd23.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState);
            pd23.PropertyName = "surface_water_storage";
            pd23.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationStateVarInfo.surface_water_storage).ValueType.TypeForCurrentValue;
            pd23.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationStateVarInfo.surface_water_storage);
            _inputs0_0.Add(pd23);
            PropertyDescription pd24 = new PropertyDescription();
            pd24.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState);
            pd24.PropertyName = "soil_moisture";
            pd24.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationStateVarInfo.soil_moisture).ValueType.TypeForCurrentValue;
            pd24.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationStateVarInfo.soil_moisture);
            _inputs0_0.Add(pd24);
            PropertyDescription pd25 = new PropertyDescription();
            pd25.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd25.PropertyName = "use_external_et0";
            pd25.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.use_external_et0).ValueType.TypeForCurrentValue;
            pd25.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.use_external_et0);
            _inputs0_0.Add(pd25);
            PropertyDescription pd26 = new PropertyDescription();
            pd26.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd26.PropertyName = "external_et0";
            pd26.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.external_et0).ValueType.TypeForCurrentValue;
            pd26.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.external_et0);
            _inputs0_0.Add(pd26);
            mo0_0.Inputs=_inputs0_0;
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd27 = new PropertyDescription();
            pd27.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd27.PropertyName = "declination";
            pd27.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.declination).ValueType.TypeForCurrentValue;
            pd27.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.declination);
            _outputs0_0.Add(pd27);
            PropertyDescription pd28 = new PropertyDescription();
            pd28.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd28.PropertyName = "astronomic_daylength";
            pd28.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.astronomic_daylength).ValueType.TypeForCurrentValue;
            pd28.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.astronomic_daylength);
            _outputs0_0.Add(pd28);
            PropertyDescription pd29 = new PropertyDescription();
            pd29.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd29.PropertyName = "effective_daylength";
            pd29.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.effective_daylength).ValueType.TypeForCurrentValue;
            pd29.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.effective_daylength);
            _outputs0_0.Add(pd29);
            PropertyDescription pd30 = new PropertyDescription();
            pd30.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd30.PropertyName = "photoperiodic_daylength";
            pd30.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.photoperiodic_daylength).ValueType.TypeForCurrentValue;
            pd30.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.photoperiodic_daylength);
            _outputs0_0.Add(pd30);
            PropertyDescription pd31 = new PropertyDescription();
            pd31.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd31.PropertyName = "actual_global_radiation";
            pd31.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_global_radiation).ValueType.TypeForCurrentValue;
            pd31.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_global_radiation);
            _outputs0_0.Add(pd31);
            PropertyDescription pd32 = new PropertyDescription();
            pd32.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd32.PropertyName = "extraterrestrial_radiation";
            pd32.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.extraterrestrial_radiation).ValueType.TypeForCurrentValue;
            pd32.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.extraterrestrial_radiation);
            _outputs0_0.Add(pd32);
            PropertyDescription pd33 = new PropertyDescription();
            pd33.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd33.PropertyName = "clear_day_radiation";
            pd33.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.clear_day_radiation).ValueType.TypeForCurrentValue;
            pd33.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.clear_day_radiation);
            _outputs0_0.Add(pd33);
            PropertyDescription pd34 = new PropertyDescription();
            pd34.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd34.PropertyName = "overcast_day_radiation";
            pd34.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.overcast_day_radiation).ValueType.TypeForCurrentValue;
            pd34.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.overcast_day_radiation);
            _outputs0_0.Add(pd34);
            PropertyDescription pd35 = new PropertyDescription();
            pd35.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd35.PropertyName = "phot_act_radiation_mean";
            pd35.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.phot_act_radiation_mean).ValueType.TypeForCurrentValue;
            pd35.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.phot_act_radiation_mean);
            _outputs0_0.Add(pd35);
            PropertyDescription pd36 = new PropertyDescription();
            pd36.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd36.PropertyName = "reference_evapotranspiration";
            pd36.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.reference_evapotranspiration).ValueType.TypeForCurrentValue;
            pd36.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.reference_evapotranspiration);
            _outputs0_0.Add(pd36);
            PropertyDescription pd37 = new PropertyDescription();
            pd37.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd37.PropertyName = "potential_evapotranspiration";
            pd37.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.potential_evapotranspiration).ValueType.TypeForCurrentValue;
            pd37.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.potential_evapotranspiration);
            _outputs0_0.Add(pd37);
            PropertyDescription pd38 = new PropertyDescription();
            pd38.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState);
            pd38.PropertyName = "surface_water_storage";
            pd38.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationStateVarInfo.surface_water_storage).ValueType.TypeForCurrentValue;
            pd38.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationStateVarInfo.surface_water_storage);
            _outputs0_0.Add(pd38);
            PropertyDescription pd39 = new PropertyDescription();
            pd39.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState);
            pd39.PropertyName = "soil_moisture";
            pd39.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationStateVarInfo.soil_moisture).ValueType.TypeForCurrentValue;
            pd39.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationStateVarInfo.soil_moisture);
            _outputs0_0.Add(pd39);
            PropertyDescription pd40 = new PropertyDescription();
            pd40.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd40.PropertyName = "evaporated_from_surface";
            pd40.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.evaporated_from_surface).ValueType.TypeForCurrentValue;
            pd40.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.evaporated_from_surface);
            _outputs0_0.Add(pd40);
            PropertyDescription pd41 = new PropertyDescription();
            pd41.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd41.PropertyName = "actual_evaporation";
            pd41.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_evaporation).ValueType.TypeForCurrentValue;
            pd41.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_evaporation);
            _outputs0_0.Add(pd41);
            PropertyDescription pd42 = new PropertyDescription();
            pd42.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd42.PropertyName = "actual_transpiration";
            pd42.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_transpiration).ValueType.TypeForCurrentValue;
            pd42.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_transpiration);
            _outputs0_0.Add(pd42);
            PropertyDescription pd43 = new PropertyDescription();
            pd43.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd43.PropertyName = "actual_evapotranspiration";
            pd43.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_evapotranspiration).ValueType.TypeForCurrentValue;
            pd43.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_evapotranspiration);
            _outputs0_0.Add(pd43);
            PropertyDescription pd44 = new PropertyDescription();
            pd44.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd44.PropertyName = "evaporation";
            pd44.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.evaporation).ValueType.TypeForCurrentValue;
            pd44.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.evaporation);
            _outputs0_0.Add(pd44);
            PropertyDescription pd45 = new PropertyDescription();
            pd45.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd45.PropertyName = "transpiration";
            pd45.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.transpiration).ValueType.TypeForCurrentValue;
            pd45.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.transpiration);
            _outputs0_0.Add(pd45);
            PropertyDescription pd46 = new PropertyDescription();
            pd46.DomainClassType = typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary);
            pd46.PropertyName = "evapotranspiration";
            pd46.PropertyType = (SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.evapotranspiration).ValueType.TypeForCurrentValue;
            pd46.PropertyVarInfo =(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.evapotranspiration);
            _outputs0_0.Add(pd46);
            mo0_0.Outputs=_outputs0_0;
            List<string> lAssStrat0_0 = new List<string>();
            lAssStrat0_0.Add(typeof(SiriusQualityEvapotranspiration.Strategies.Radiation).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualityEvapotranspiration.Strategies.NetRadiation).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualityEvapotranspiration.Strategies.StomataResistance).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualityEvapotranspiration.Strategies.CalcStomataResistance).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualityEvapotranspiration.Strategies.SaturatedVaporPressure).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualityEvapotranspiration.Strategies.SaturationVaporPressureDeficit).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualityEvapotranspiration.Strategies.ReferenceEvapotranspiration).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualityEvapotranspiration.Strategies.PotentialEvapotranspiration).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualityEvapotranspiration.Strategies.ActualEvapotranspiration).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualityEvapotranspiration.Strategies.UseExtET0).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualityEvapotranspiration.Strategies.UseExtVaporPressure).FullName);
            mo0_0.AssociatedStrategies = lAssStrat0_0;
            _modellingOptionsManager = new ModellingOptionsManager(mo0_0);
            SetStaticParametersVarInfoDefinitions();
            SetPublisherData();
        }

        public string Description
        {
            get { return "" ;}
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
            return new List<Type>() {  typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState), typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState), typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationRate), typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary), typeof(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous)};
        }

        public double latitude
        {
            get
            {
                 return _Radiation.latitude; 
            }
            set
            {
                _Radiation.latitude = value;
            }
        }
        public double reference_albedo
        {
            get
            {
                 return _NetRadiation.reference_albedo; 
            }
            set
            {
                _NetRadiation.reference_albedo = value;
            }
        }
        public double height_nn
        {
            get
            {
                 return _NetRadiation.height_nn; 
            }
            set
            {
                _NetRadiation.height_nn = value;
                _ReferenceEvapotranspiration.height_nn = value;
            }
        }
        public double saturation_beta
        {
            get
            {
                 return _StomataResistance.saturation_beta; 
            }
            set
            {
                _StomataResistance.saturation_beta = value;
            }
        }
        public double stomata_conductance_alpha
        {
            get
            {
                 return _StomataResistance.stomata_conductance_alpha; 
            }
            set
            {
                _StomataResistance.stomata_conductance_alpha = value;
            }
        }
        public int carboxylation_pathway
        {
            get
            {
                 return _StomataResistance.carboxylation_pathway; 
            }
            set
            {
                _StomataResistance.carboxylation_pathway = value;
            }
        }
        public double latent_heat_of_vaporization
        {
            get
            {
                 return _ReferenceEvapotranspiration.latent_heat_of_vaporization; 
            }
            set
            {
                _ReferenceEvapotranspiration.latent_heat_of_vaporization = value;
            }
        }
        public double evaporation_zeta
        {
            get
            {
                 return _ActualEvapotranspiration.evaporation_zeta; 
            }
            set
            {
                _ActualEvapotranspiration.evaporation_zeta = value;
            }
        }
        public double maximum_evaporation_impact_depth
        {
            get
            {
                 return _ActualEvapotranspiration.maximum_evaporation_impact_depth; 
            }
            set
            {
                _ActualEvapotranspiration.maximum_evaporation_impact_depth = value;
            }
        }
        public int evaporation_reduction_method
        {
            get
            {
                 return _ActualEvapotranspiration.evaporation_reduction_method; 
            }
            set
            {
                _ActualEvapotranspiration.evaporation_reduction_method = value;
            }
        }
        public double xsa_critical_soil_moisture
        {
            get
            {
                 return _ActualEvapotranspiration.xsa_critical_soil_moisture; 
            }
            set
            {
                _ActualEvapotranspiration.xsa_critical_soil_moisture = value;
            }
        }
        public int no_of_soil_layers
        {
            get
            {
                 return _ActualEvapotranspiration.no_of_soil_layers; 
            }
            set
            {
                _ActualEvapotranspiration.no_of_soil_layers = value;
            }
        }
        public int no_of_soil_moisture_layers
        {
            get
            {
                 return _ActualEvapotranspiration.no_of_soil_moisture_layers; 
            }
            set
            {
                _ActualEvapotranspiration.no_of_soil_moisture_layers = value;
            }
        }
        public double[] layer_thickness
        {
            get
            {
                 return _ActualEvapotranspiration.layer_thickness; 
            }
            set
            {
                _ActualEvapotranspiration.layer_thickness = value;
            }
        }
        public double[] permanent_wilting_point
        {
            get
            {
                 return _ActualEvapotranspiration.permanent_wilting_point; 
            }
            set
            {
                _ActualEvapotranspiration.permanent_wilting_point = value;
            }
        }
        public double[] field_capacity
        {
            get
            {
                 return _ActualEvapotranspiration.field_capacity; 
            }
            set
            {
                _ActualEvapotranspiration.field_capacity = value;
            }
        }
        public double initial_moisture_of_fc
        {
            get
            {
                 return _ActualEvapotranspiration.initial_moisture_of_fc; 
            }
            set
            {
                _ActualEvapotranspiration.initial_moisture_of_fc = value;
            }
        }

        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
            _Radiation.SetParametersDefaultValue();
            _NetRadiation.SetParametersDefaultValue();
            _StomataResistance.SetParametersDefaultValue();
            _CalcStomataResistance.SetParametersDefaultValue();
            _SaturatedVaporPressure.SetParametersDefaultValue();
            _SaturationVaporPressureDeficit.SetParametersDefaultValue();
            _ReferenceEvapotranspiration.SetParametersDefaultValue();
            _PotentialEvapotranspiration.SetParametersDefaultValue();
            _ActualEvapotranspiration.SetParametersDefaultValue();
            _UseExtET0.SetParametersDefaultValue();
            _UseExtVaporPressure.SetParametersDefaultValue();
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

            reference_albedoVarInfo.Name = "reference_albedo";
            reference_albedoVarInfo.Description = "reference albedo";
            reference_albedoVarInfo.MaxValue = 1;
            reference_albedoVarInfo.MinValue = 0;
            reference_albedoVarInfo.DefaultValue = 0;
            reference_albedoVarInfo.Units = "dimensionless";
            reference_albedoVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            height_nnVarInfo.Name = "height_nn";
            height_nnVarInfo.Description = "height above sea level";
            height_nnVarInfo.MaxValue = 9999;
            height_nnVarInfo.MinValue = -9999;
            height_nnVarInfo.DefaultValue = 0;
            height_nnVarInfo.Units = "m";
            height_nnVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            saturation_betaVarInfo.Name = "saturation_beta";
            saturation_betaVarInfo.Description = "Original: Yu et al. 2001; beta = 3.5";
            saturation_betaVarInfo.MaxValue = -1D;
            saturation_betaVarInfo.MinValue = -1D;
            saturation_betaVarInfo.DefaultValue = 2.5;
            saturation_betaVarInfo.Units = "";
            saturation_betaVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            stomata_conductance_alphaVarInfo.Name = "stomata_conductance_alpha";
            stomata_conductance_alphaVarInfo.Description = "Original: Yu et al. 2001; alpha = 0.06 mol/m2/s";
            stomata_conductance_alphaVarInfo.MaxValue = -1D;
            stomata_conductance_alphaVarInfo.MinValue = -1D;
            stomata_conductance_alphaVarInfo.DefaultValue = 40;
            stomata_conductance_alphaVarInfo.Units = "mmol/m2/s";
            stomata_conductance_alphaVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            carboxylation_pathwayVarInfo.Name = "carboxylation_pathway";
            carboxylation_pathwayVarInfo.Description = "Is it a C3 (=1) or C4 (=2) crop. (0 = no crop)";
            carboxylation_pathwayVarInfo.MaxValue = 2;
            carboxylation_pathwayVarInfo.MinValue = 0;
            carboxylation_pathwayVarInfo.DefaultValue = 0;
            carboxylation_pathwayVarInfo.Units = "dimensionless";
            carboxylation_pathwayVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Integer");

            latent_heat_of_vaporizationVarInfo.Name = "latent_heat_of_vaporization";
            latent_heat_of_vaporizationVarInfo.Description = "latent heat of vaporization lambda (0: MONICA's constants, 0.408 = 1/2.45 and psychrometric constant 0.000665 * pressure)";
            latent_heat_of_vaporizationVarInfo.MaxValue = 10;
            latent_heat_of_vaporizationVarInfo.MinValue = 0;
            latent_heat_of_vaporizationVarInfo.DefaultValue = 0;
            latent_heat_of_vaporizationVarInfo.Units = "MJ/kg";
            latent_heat_of_vaporizationVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            evaporation_zetaVarInfo.Name = "evaporation_zeta";
            evaporation_zetaVarInfo.Description = "shape factor";
            evaporation_zetaVarInfo.MaxValue = 40;
            evaporation_zetaVarInfo.MinValue = 0;
            evaporation_zetaVarInfo.DefaultValue = 40;
            evaporation_zetaVarInfo.Units = "dimensionless";
            evaporation_zetaVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            maximum_evaporation_impact_depthVarInfo.Name = "maximum_evaporation_impact_depth";
            maximum_evaporation_impact_depthVarInfo.Description = "maximumEvaporationImpactDepth";
            maximum_evaporation_impact_depthVarInfo.MaxValue = -1D;
            maximum_evaporation_impact_depthVarInfo.MinValue = 0;
            maximum_evaporation_impact_depthVarInfo.DefaultValue = 5;
            maximum_evaporation_impact_depthVarInfo.Units = "dm";
            maximum_evaporation_impact_depthVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            evaporation_reduction_methodVarInfo.Name = "evaporation_reduction_method";
            evaporation_reduction_methodVarInfo.Description = "THESEUS (0) or HERMES (1) evaporation reduction method";
            evaporation_reduction_methodVarInfo.MaxValue = 1;
            evaporation_reduction_methodVarInfo.MinValue = 0;
            evaporation_reduction_methodVarInfo.DefaultValue = 1;
            evaporation_reduction_methodVarInfo.Units = "dimensionless";
            evaporation_reduction_methodVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Integer");

            xsa_critical_soil_moistureVarInfo.Name = "xsa_critical_soil_moisture";
            xsa_critical_soil_moistureVarInfo.Description = "XSACriticalSoilMoisture";
            xsa_critical_soil_moistureVarInfo.MaxValue = 1.5;
            xsa_critical_soil_moistureVarInfo.MinValue = 0;
            xsa_critical_soil_moistureVarInfo.DefaultValue = 0.1;
            xsa_critical_soil_moistureVarInfo.Units = "m3/m3";
            xsa_critical_soil_moistureVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            no_of_soil_layersVarInfo.Name = "no_of_soil_layers";
            no_of_soil_layersVarInfo.Description = "number of soil layers";
            no_of_soil_layersVarInfo.MaxValue = -1D;
            no_of_soil_layersVarInfo.MinValue = 0;
            no_of_soil_layersVarInfo.DefaultValue = 20;
            no_of_soil_layersVarInfo.Units = "dimensionless";
            no_of_soil_layersVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Integer");

            no_of_soil_moisture_layersVarInfo.Name = "no_of_soil_moisture_layers";
            no_of_soil_moisture_layersVarInfo.Description = "number of soil layers + 1";
            no_of_soil_moisture_layersVarInfo.MaxValue = -1D;
            no_of_soil_moisture_layersVarInfo.MinValue = 0;
            no_of_soil_moisture_layersVarInfo.DefaultValue = 21;
            no_of_soil_moisture_layersVarInfo.Units = "dimensionless";
            no_of_soil_moisture_layersVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Integer");

            layer_thicknessVarInfo.Name = "layer_thickness";
            layer_thicknessVarInfo.Description = "layer thickness array";
            layer_thicknessVarInfo.MaxValue = -1D;
            layer_thicknessVarInfo.MinValue = -1D;
            layer_thicknessVarInfo.DefaultValue = -1D;
            layer_thicknessVarInfo.Units = "m";
            layer_thicknessVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("ArrayDouble");

            permanent_wilting_pointVarInfo.Name = "permanent_wilting_point";
            permanent_wilting_pointVarInfo.Description = "permanent wilting point array";
            permanent_wilting_pointVarInfo.MaxValue = -1D;
            permanent_wilting_pointVarInfo.MinValue = -1D;
            permanent_wilting_pointVarInfo.DefaultValue = -1D;
            permanent_wilting_pointVarInfo.Units = "m3/m3";
            permanent_wilting_pointVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("ArrayDouble");

            field_capacityVarInfo.Name = "field_capacity";
            field_capacityVarInfo.Description = "field capacity array";
            field_capacityVarInfo.MaxValue = -1D;
            field_capacityVarInfo.MinValue = -1D;
            field_capacityVarInfo.DefaultValue = -1D;
            field_capacityVarInfo.Units = "m3/m3";
            field_capacityVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("ArrayDouble");

            initial_moisture_of_fcVarInfo.Name = "initial_moisture_of_fc";
            initial_moisture_of_fcVarInfo.Description = "initial soil moisture as a fraction of the field capacity (above 1 up to saturation)";
            initial_moisture_of_fcVarInfo.MaxValue = -1D;
            initial_moisture_of_fcVarInfo.MinValue = 0;
            initial_moisture_of_fcVarInfo.DefaultValue = 1;
            initial_moisture_of_fcVarInfo.Units = "dimensionless";
            initial_moisture_of_fcVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
        }

        public static VarInfo latitudeVarInfo
        {
            get { return SiriusQualityEvapotranspiration.Strategies.Radiation.latitudeVarInfo;} 
        }

        public static VarInfo reference_albedoVarInfo
        {
            get { return SiriusQualityEvapotranspiration.Strategies.NetRadiation.reference_albedoVarInfo;} 
        }

        public static VarInfo height_nnVarInfo
        {
            get { return SiriusQualityEvapotranspiration.Strategies.NetRadiation.height_nnVarInfo;} 
        }

        public static VarInfo saturation_betaVarInfo
        {
            get { return SiriusQualityEvapotranspiration.Strategies.StomataResistance.saturation_betaVarInfo;} 
        }

        public static VarInfo stomata_conductance_alphaVarInfo
        {
            get { return SiriusQualityEvapotranspiration.Strategies.StomataResistance.stomata_conductance_alphaVarInfo;} 
        }

        public static VarInfo carboxylation_pathwayVarInfo
        {
            get { return SiriusQualityEvapotranspiration.Strategies.StomataResistance.carboxylation_pathwayVarInfo;} 
        }

        public static VarInfo latent_heat_of_vaporizationVarInfo
        {
            get { return SiriusQualityEvapotranspiration.Strategies.ReferenceEvapotranspiration.latent_heat_of_vaporizationVarInfo;} 
        }

        public static VarInfo evaporation_zetaVarInfo
        {
            get { return SiriusQualityEvapotranspiration.Strategies.ActualEvapotranspiration.evaporation_zetaVarInfo;} 
        }

        public static VarInfo maximum_evaporation_impact_depthVarInfo
        {
            get { return SiriusQualityEvapotranspiration.Strategies.ActualEvapotranspiration.maximum_evaporation_impact_depthVarInfo;} 
        }

        public static VarInfo evaporation_reduction_methodVarInfo
        {
            get { return SiriusQualityEvapotranspiration.Strategies.ActualEvapotranspiration.evaporation_reduction_methodVarInfo;} 
        }

        public static VarInfo xsa_critical_soil_moistureVarInfo
        {
            get { return SiriusQualityEvapotranspiration.Strategies.ActualEvapotranspiration.xsa_critical_soil_moistureVarInfo;} 
        }

        public static VarInfo no_of_soil_layersVarInfo
        {
            get { return SiriusQualityEvapotranspiration.Strategies.ActualEvapotranspiration.no_of_soil_layersVarInfo;} 
        }

        public static VarInfo no_of_soil_moisture_layersVarInfo
        {
            get { return SiriusQualityEvapotranspiration.Strategies.ActualEvapotranspiration.no_of_soil_moisture_layersVarInfo;} 
        }

        public static VarInfo layer_thicknessVarInfo
        {
            get { return SiriusQualityEvapotranspiration.Strategies.ActualEvapotranspiration.layer_thicknessVarInfo;} 
        }

        public static VarInfo permanent_wilting_pointVarInfo
        {
            get { return SiriusQualityEvapotranspiration.Strategies.ActualEvapotranspiration.permanent_wilting_pointVarInfo;} 
        }

        public static VarInfo field_capacityVarInfo
        {
            get { return SiriusQualityEvapotranspiration.Strategies.ActualEvapotranspiration.field_capacityVarInfo;} 
        }

        public static VarInfo initial_moisture_of_fcVarInfo
        {
            get { return SiriusQualityEvapotranspiration.Strategies.ActualEvapotranspiration.initial_moisture_of_fcVarInfo;} 
        }

        public string TestPostConditions(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState s,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState s1,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationRate r,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary a,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.declination.CurrentValue=a.declination;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.astronomic_daylength.CurrentValue=a.astronomic_daylength;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.effective_daylength.CurrentValue=a.effective_daylength;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.photoperiodic_daylength.CurrentValue=a.photoperiodic_daylength;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_global_radiation.CurrentValue=a.actual_global_radiation;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.extraterrestrial_radiation.CurrentValue=a.extraterrestrial_radiation;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.clear_day_radiation.CurrentValue=a.clear_day_radiation;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.overcast_day_radiation.CurrentValue=a.overcast_day_radiation;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.phot_act_radiation_mean.CurrentValue=a.phot_act_radiation_mean;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.reference_evapotranspiration.CurrentValue=a.reference_evapotranspiration;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.potential_evapotranspiration.CurrentValue=a.potential_evapotranspiration;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationStateVarInfo.surface_water_storage.CurrentValue=s.surface_water_storage;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationStateVarInfo.soil_moisture.CurrentValue=s.soil_moisture;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.evaporated_from_surface.CurrentValue=a.evaporated_from_surface;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_evaporation.CurrentValue=a.actual_evaporation;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_transpiration.CurrentValue=a.actual_transpiration;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_evapotranspiration.CurrentValue=a.actual_evapotranspiration;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.evaporation.CurrentValue=a.evaporation;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.transpiration.CurrentValue=a.transpiration;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.evapotranspiration.CurrentValue=a.evapotranspiration;

                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 

                RangeBasedCondition r44 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.declination);
                if(r44.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.declination.ValueType)){prc.AddCondition(r44);}
                RangeBasedCondition r45 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.astronomic_daylength);
                if(r45.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.astronomic_daylength.ValueType)){prc.AddCondition(r45);}
                RangeBasedCondition r46 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.effective_daylength);
                if(r46.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.effective_daylength.ValueType)){prc.AddCondition(r46);}
                RangeBasedCondition r47 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.photoperiodic_daylength);
                if(r47.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.photoperiodic_daylength.ValueType)){prc.AddCondition(r47);}
                RangeBasedCondition r48 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_global_radiation);
                if(r48.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_global_radiation.ValueType)){prc.AddCondition(r48);}
                RangeBasedCondition r49 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.extraterrestrial_radiation);
                if(r49.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.extraterrestrial_radiation.ValueType)){prc.AddCondition(r49);}
                RangeBasedCondition r50 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.clear_day_radiation);
                if(r50.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.clear_day_radiation.ValueType)){prc.AddCondition(r50);}
                RangeBasedCondition r51 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.overcast_day_radiation);
                if(r51.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.overcast_day_radiation.ValueType)){prc.AddCondition(r51);}
                RangeBasedCondition r52 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.phot_act_radiation_mean);
                if(r52.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.phot_act_radiation_mean.ValueType)){prc.AddCondition(r52);}
                RangeBasedCondition r53 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.reference_evapotranspiration);
                if(r53.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.reference_evapotranspiration.ValueType)){prc.AddCondition(r53);}
                RangeBasedCondition r54 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.potential_evapotranspiration);
                if(r54.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.potential_evapotranspiration.ValueType)){prc.AddCondition(r54);}
                RangeBasedCondition r55 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationStateVarInfo.surface_water_storage);
                if(r55.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationStateVarInfo.surface_water_storage.ValueType)){prc.AddCondition(r55);}
                RangeBasedCondition r56 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationStateVarInfo.soil_moisture);
                if(r56.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationStateVarInfo.soil_moisture.ValueType)){prc.AddCondition(r56);}
                RangeBasedCondition r57 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.evaporated_from_surface);
                if(r57.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.evaporated_from_surface.ValueType)){prc.AddCondition(r57);}
                RangeBasedCondition r58 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_evaporation);
                if(r58.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_evaporation.ValueType)){prc.AddCondition(r58);}
                RangeBasedCondition r59 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_transpiration);
                if(r59.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_transpiration.ValueType)){prc.AddCondition(r59);}
                RangeBasedCondition r60 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_evapotranspiration);
                if(r60.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.actual_evapotranspiration.ValueType)){prc.AddCondition(r60);}
                RangeBasedCondition r61 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.evaporation);
                if(r61.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.evaporation.ValueType)){prc.AddCondition(r61);}
                RangeBasedCondition r62 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.transpiration);
                if(r62.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.transpiration.ValueType)){prc.AddCondition(r62);}
                RangeBasedCondition r63 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.evapotranspiration);
                if(r63.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.evapotranspiration.ValueType)){prc.AddCondition(r63);}

                string ret = "";
                ret += _Radiation.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                ret += _NetRadiation.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                ret += _StomataResistance.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                ret += _CalcStomataResistance.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                ret += _SaturatedVaporPressure.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                ret += _SaturationVaporPressureDeficit.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                ret += _ReferenceEvapotranspiration.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                ret += _PotentialEvapotranspiration.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                ret += _ActualEvapotranspiration.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                ret += _UseExtET0.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                ret += _UseExtVaporPressure.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                if (ret != "") { pre.TestsOut(ret, true, "   postconditions tests of associated classes"); }

                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component SiriusQuality.Evapotranspiration, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState s,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState s1,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationRate r,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary a,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.global_radiation.CurrentValue=ex.global_radiation;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.julian_day.CurrentValue=ex.julian_day;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.sunshine_hours.CurrentValue=ex.sunshine_hours;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.max_air_temperature.CurrentValue=ex.max_air_temperature;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.min_air_temperature.CurrentValue=ex.min_air_temperature;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.use_external_vapor_pressure.CurrentValue=a.use_external_vapor_pressure;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.external_vapor_pressure.CurrentValue=a.external_vapor_pressure;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.relative_humidity.CurrentValue=ex.relative_humidity;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.calc_stomata_resistance.CurrentValue=a.calc_stomata_resistance;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.fixed_stomata_resistance.CurrentValue=a.fixed_stomata_resistance;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.gross_photosynthesis_reference_mol.CurrentValue=a.gross_photosynthesis_reference_mol;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.atmospheric_co2_concentration.CurrentValue=ex.atmospheric_co2_concentration;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.mean_air_temperature.CurrentValue=ex.mean_air_temperature;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.wind_speed.CurrentValue=ex.wind_speed;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.wind_speed_height.CurrentValue=ex.wind_speed_height;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.kc_factor.CurrentValue=ex.kc_factor;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.developmental_stage.CurrentValue=ex.developmental_stage;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.crop_remaining_evapotranspiration.CurrentValue=ex.crop_remaining_evapotranspiration;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.has_snow_cover.CurrentValue=ex.has_snow_cover;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.crop_transpiration.CurrentValue=ex.crop_transpiration;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.crop_evaporated_from_intercepted.CurrentValue=ex.crop_evaporated_from_intercepted;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.percentage_soil_coverage.CurrentValue=ex.percentage_soil_coverage;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationStateVarInfo.surface_water_storage.CurrentValue=s.surface_water_storage;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationStateVarInfo.soil_moisture.CurrentValue=s.soil_moisture;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.use_external_et0.CurrentValue=a.use_external_et0;
                SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.external_et0.CurrentValue=a.external_et0;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.global_radiation);
                if(r1.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.global_radiation.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.julian_day);
                if(r2.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.julian_day.ValueType)){prc.AddCondition(r2);}
                RangeBasedCondition r3 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.sunshine_hours);
                if(r3.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.sunshine_hours.ValueType)){prc.AddCondition(r3);}
                RangeBasedCondition r4 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.max_air_temperature);
                if(r4.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.max_air_temperature.ValueType)){prc.AddCondition(r4);}
                RangeBasedCondition r5 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.min_air_temperature);
                if(r5.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.min_air_temperature.ValueType)){prc.AddCondition(r5);}
                RangeBasedCondition r6 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.use_external_vapor_pressure);
                if(r6.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.use_external_vapor_pressure.ValueType)){prc.AddCondition(r6);}
                RangeBasedCondition r7 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.external_vapor_pressure);
                if(r7.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.external_vapor_pressure.ValueType)){prc.AddCondition(r7);}
                RangeBasedCondition r8 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.relative_humidity);
                if(r8.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.relative_humidity.ValueType)){prc.AddCondition(r8);}
                RangeBasedCondition r9 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.calc_stomata_resistance);
                if(r9.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.calc_stomata_resistance.ValueType)){prc.AddCondition(r9);}
                RangeBasedCondition r10 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.fixed_stomata_resistance);
                if(r10.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.fixed_stomata_resistance.ValueType)){prc.AddCondition(r10);}
                RangeBasedCondition r11 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.gross_photosynthesis_reference_mol);
                if(r11.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.gross_photosynthesis_reference_mol.ValueType)){prc.AddCondition(r11);}
                RangeBasedCondition r12 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.atmospheric_co2_concentration);
                if(r12.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.atmospheric_co2_concentration.ValueType)){prc.AddCondition(r12);}
                RangeBasedCondition r13 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.mean_air_temperature);
                if(r13.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.mean_air_temperature.ValueType)){prc.AddCondition(r13);}
                RangeBasedCondition r14 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.wind_speed);
                if(r14.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.wind_speed.ValueType)){prc.AddCondition(r14);}
                RangeBasedCondition r15 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.wind_speed_height);
                if(r15.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.wind_speed_height.ValueType)){prc.AddCondition(r15);}
                RangeBasedCondition r16 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.kc_factor);
                if(r16.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.kc_factor.ValueType)){prc.AddCondition(r16);}
                RangeBasedCondition r17 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.developmental_stage);
                if(r17.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.developmental_stage.ValueType)){prc.AddCondition(r17);}
                RangeBasedCondition r18 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.crop_remaining_evapotranspiration);
                if(r18.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.crop_remaining_evapotranspiration.ValueType)){prc.AddCondition(r18);}
                RangeBasedCondition r19 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.has_snow_cover);
                if(r19.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.has_snow_cover.ValueType)){prc.AddCondition(r19);}
                RangeBasedCondition r20 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.crop_transpiration);
                if(r20.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.crop_transpiration.ValueType)){prc.AddCondition(r20);}
                RangeBasedCondition r21 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.crop_evaporated_from_intercepted);
                if(r21.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.crop_evaporated_from_intercepted.ValueType)){prc.AddCondition(r21);}
                RangeBasedCondition r22 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.percentage_soil_coverage);
                if(r22.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenousVarInfo.percentage_soil_coverage.ValueType)){prc.AddCondition(r22);}
                RangeBasedCondition r23 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationStateVarInfo.surface_water_storage);
                if(r23.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationStateVarInfo.surface_water_storage.ValueType)){prc.AddCondition(r23);}
                RangeBasedCondition r24 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationStateVarInfo.soil_moisture);
                if(r24.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationStateVarInfo.soil_moisture.ValueType)){prc.AddCondition(r24);}
                RangeBasedCondition r25 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.use_external_et0);
                if(r25.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.use_external_et0.ValueType)){prc.AddCondition(r25);}
                RangeBasedCondition r26 = new RangeBasedCondition(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.external_et0);
                if(r26.ApplicableVarInfoValueTypes.Contains( SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliaryVarInfo.external_et0.ValueType)){prc.AddCondition(r26);}

                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("latitude")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("reference_albedo")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("height_nn")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("saturation_beta")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("stomata_conductance_alpha")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("carboxylation_pathway")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("latent_heat_of_vaporization")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("evaporation_zeta")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("maximum_evaporation_impact_depth")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("evaporation_reduction_method")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("xsa_critical_soil_moisture")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("no_of_soil_layers")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("no_of_soil_moisture_layers")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("layer_thickness")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("permanent_wilting_point")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("field_capacity")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("initial_moisture_of_fc")));
                string ret = "";
                ret += _Radiation.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                ret += _NetRadiation.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                ret += _StomataResistance.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                ret += _CalcStomataResistance.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                ret += _SaturatedVaporPressure.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                ret += _SaturationVaporPressureDeficit.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                ret += _ReferenceEvapotranspiration.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                ret += _PotentialEvapotranspiration.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                ret += _ActualEvapotranspiration.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                ret += _UseExtET0.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                ret += _UseExtVaporPressure.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualityEvapotranspiration.Strategies.Evapotranspiration");
                if (ret != "") { pre.TestsOut(ret, true, "   preconditions tests of associated classes"); }

                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in component " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component SiriusQuality.Evapotranspiration, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState s,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState s1,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationRate r,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary a,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SiriusQualityEvapotranspiration, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        private void CalculateModel(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState s,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState s1,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationRate r,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary a,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous ex)
        {
            EstimateOfAssociatedClasses(s, s1, r, a, ex);
        }

        //Declaration of the associated strategies
        Radiation _Radiation = new Radiation();
        NetRadiation _NetRadiation = new NetRadiation();
        StomataResistance _StomataResistance = new StomataResistance();
        CalcStomataResistance _CalcStomataResistance = new CalcStomataResistance();
        SaturatedVaporPressure _SaturatedVaporPressure = new SaturatedVaporPressure();
        SaturationVaporPressureDeficit _SaturationVaporPressureDeficit = new SaturationVaporPressureDeficit();
        ReferenceEvapotranspiration _ReferenceEvapotranspiration = new ReferenceEvapotranspiration();
        PotentialEvapotranspiration _PotentialEvapotranspiration = new PotentialEvapotranspiration();
        ActualEvapotranspiration _ActualEvapotranspiration = new ActualEvapotranspiration();
        UseExtET0 _UseExtET0 = new UseExtET0();
        UseExtVaporPressure _UseExtVaporPressure = new UseExtVaporPressure();

        private void EstimateOfAssociatedClasses(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState s,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState s1,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationRate r,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary a,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous ex)
        {
            _Radiation.Estimate(s,s1, r, a, ex);
            _SaturatedVaporPressure.Estimate(s,s1, r, a, ex);
            a.internal_vapor_pressure = a.vapor_pressure;
            _UseExtVaporPressure.Estimate(s,s1, r, a, ex);
            _NetRadiation.Estimate(s,s1, r, a, ex);
            _SaturationVaporPressureDeficit.Estimate(s,s1, r, a, ex);
            _StomataResistance.Estimate(s,s1, r, a, ex);
            a.calculated_stomata_resistance = a.stomata_resistance;
            _CalcStomataResistance.Estimate(s,s1, r, a, ex);
            _ReferenceEvapotranspiration.Estimate(s,s1, r, a, ex);
            a.internal_et0 = a.reference_evapotranspiration;
            _UseExtET0.Estimate(s,s1, r, a, ex);
            a.reference_evapotranspiration = a.et0;
            _PotentialEvapotranspiration.Estimate(s,s1, r, a, ex);
            _ActualEvapotranspiration.Estimate(s,s1, r, a, ex);
        }

        public void Init(SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState s,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationState s1,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationRate r,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationAuxiliary a,SiriusQualityEvapotranspiration.DomainClass.EvapotranspirationExogenous ex)
        {
            Tuple.Create(s.surface_water_storage, s.soil_moisture) = init_actualevapotranspiration(evaporation_zeta, maximum_evaporation_impact_depth, evaporation_reduction_method, xsa_critical_soil_moisture, no_of_soil_layers, no_of_soil_moisture_layers, layer_thickness, permanent_wilting_point, field_capacity, initial_moisture_of_fc, ex.kc_factor, ex.has_snow_cover, ex.developmental_stage, ex.crop_transpiration, ex.crop_evaporated_from_intercepted, ex.percentage_soil_coverage);
        }

        public EvapotranspirationComponent(EvapotranspirationComponent toCopy): this() // copy constructor 
        {
                latitude = toCopy.latitude;
                reference_albedo = toCopy.reference_albedo;
                height_nn = toCopy.height_nn;
                saturation_beta = toCopy.saturation_beta;
                stomata_conductance_alpha = toCopy.stomata_conductance_alpha;
                carboxylation_pathway = toCopy.carboxylation_pathway;
                latent_heat_of_vaporization = toCopy.latent_heat_of_vaporization;
                evaporation_zeta = toCopy.evaporation_zeta;
                maximum_evaporation_impact_depth = toCopy.maximum_evaporation_impact_depth;
                evaporation_reduction_method = toCopy.evaporation_reduction_method;
                xsa_critical_soil_moisture = toCopy.xsa_critical_soil_moisture;
                no_of_soil_layers = toCopy.no_of_soil_layers;
                no_of_soil_moisture_layers = toCopy.no_of_soil_moisture_layers;
                
        for (int i = 0; i < no_of_soil_moisture_layers; i++)
            { layer_thickness[i] = toCopy.layer_thickness[i]; }
    
                
        for (int i = 0; i < no_of_soil_moisture_layers; i++)
            { permanent_wilting_point[i] = toCopy.permanent_wilting_point[i]; }
    
                
        for (int i = 0; i < no_of_soil_moisture_layers; i++)
            { field_capacity[i] = toCopy.field_capacity[i]; }
    
                initial_moisture_of_fc = toCopy.initial_moisture_of_fc;
            }
        }
    }