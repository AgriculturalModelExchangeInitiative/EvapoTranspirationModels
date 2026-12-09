
#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
#include "EvapotranspirationState.h"
#include "EvapotranspirationRate.h"
#include "EvapotranspirationAuxiliary.h"
#include "EvapotranspirationExogenous.h"
namespace Monica_Evapotranspiration {
class ActualEvapotranspiration
{
    private:
        double evaporation_zeta ;
        double maximum_evaporation_impact_depth ;
        int evaporation_reduction_method ;
        double xsa_critical_soil_moisture ;
        int no_of_soil_layers ;
        int no_of_soil_moisture_layers ;
        std::vector<double> layer_thickness ;
        std::vector<double> permanent_wilting_point ;
        std::vector<double> field_capacity ;
        double initial_moisture_of_fc ;
    public:
        ActualEvapotranspiration();
        void Calculate_Model(EvapotranspirationState &s, EvapotranspirationState &s1, EvapotranspirationRate &r, EvapotranspirationAuxiliary &a, EvapotranspirationExogenous &ex);
        void Init(EvapotranspirationState &s, EvapotranspirationState &s1, EvapotranspirationRate &r, EvapotranspirationAuxiliary &a, EvapotranspirationExogenous &ex);
        double bound(double lower, double value, double upper);
        double get_deprivation_factor(int layer_no, double deprivation_depth, double zeta, double layer_thickness);
        double e_reducer_1(double pwp, double fc, double sm, double percentage_soil_coverage, double reference_evapotranspiration, int evaporation_reduction_method, double xsa_critical_soil_moisture);
        double getevaporation_zeta();
        void setevaporation_zeta(double _evaporation_zeta);
        double getmaximum_evaporation_impact_depth();
        void setmaximum_evaporation_impact_depth(double _maximum_evaporation_impact_depth);
        int getevaporation_reduction_method();
        void setevaporation_reduction_method(int _evaporation_reduction_method);
        double getxsa_critical_soil_moisture();
        void setxsa_critical_soil_moisture(double _xsa_critical_soil_moisture);
        int getno_of_soil_layers();
        void setno_of_soil_layers(int _no_of_soil_layers);
        int getno_of_soil_moisture_layers();
        void setno_of_soil_moisture_layers(int _no_of_soil_moisture_layers);
        std::vector<double> & getlayer_thickness();
        void setlayer_thickness(const std::vector<double> &  _layer_thickness);
        std::vector<double> & getpermanent_wilting_point();
        void setpermanent_wilting_point(const std::vector<double> &  _permanent_wilting_point);
        std::vector<double> & getfield_capacity();
        void setfield_capacity(const std::vector<double> &  _field_capacity);
        double getinitial_moisture_of_fc();
        void setinitial_moisture_of_fc(double _initial_moisture_of_fc);

};
}
