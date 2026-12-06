#include "PsychrometricConstant.h"
#include "SlopeSaturationVapourPressure.h"
#include "SaturationVapourPressureDeficit.h"
#include "LatentHeatOfVaporization.h"
#include "ExtraterrestrialRadiation.h"
#include "InsolationFraction.h"
#include "NetRadiation.h"
#include "PenmanReferenceET.h"

namespace stics_penman_pkg {
class SticsPenmanComponent
{
    private:
        double atmosphericPressure ;
        bool prescribeLatentHeat ;
        double latentHeatPrescribed ;
        double latitude ;
        double angstromA ;
        double angstromB ;
        double albedo ;
    public:
        SticsPenmanComponent();
        SticsPenmanComponent(SticsPenmanComponent& copy);
        void Calculate_Model(SticsPenmanState &s, SticsPenmanState &s1, SticsPenmanRate &r, SticsPenmanAuxiliary &a, SticsPenmanExogenous &ex);
        void Init(SticsPenmanState &s, SticsPenmanState &s1, SticsPenmanRate &r, SticsPenmanAuxiliary &a, SticsPenmanExogenous &ex);
        double getatmosphericPressure();
        void setatmosphericPressure(double _atmosphericPressure);
        bool getprescribeLatentHeat();
        void setprescribeLatentHeat(bool _prescribeLatentHeat);
        double getlatentHeatPrescribed();
        void setlatentHeatPrescribed(double _latentHeatPrescribed);
        double getlatitude();
        void setlatitude(double _latitude);
        double getangstromA();
        void setangstromA(double _angstromA);
        double getangstromB();
        void setangstromB(double _angstromB);
        double getalbedo();
        void setalbedo(double _albedo);

        PsychrometricConstant _PsychrometricConstant;
        SlopeSaturationVapourPressure _SlopeSaturationVapourPressure;
        SaturationVapourPressureDeficit _SaturationVapourPressureDeficit;
        LatentHeatOfVaporization _LatentHeatOfVaporization;
        ExtraterrestrialRadiation _ExtraterrestrialRadiation;
        InsolationFraction _InsolationFraction;
        NetRadiation _NetRadiation;
        PenmanReferenceET _PenmanReferenceET;

};
}
