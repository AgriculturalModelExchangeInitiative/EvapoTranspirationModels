"""Generated Crop2ML-to-eCrops variable mappings."""

from ecrops.Printable import Printable
from ecrops.Step import Step


class LinkInputsToEquilibriumEvaporation(Step):
    """Map inputs required by EquilibriumEvaporation."""

    def getparameterslist(self):
        return {}

    def getinputslist(self):
        return {'PsychrometricConstant.psychrometricConstant': {'Description': 'psychrometric constant; STICS gamma', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.psychrometric_constant.outputs.psychrometricConstant'}, 'SlopeSaturationVapourPressure.slopeVapourPressure': {'Description': 'slope of the saturation vapour pressure curve; STICS delt', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.slope_saturation_vapour_pressure.outputs.slopeVapourPressure'}, 'NetRadiationEquilibrium.netRadiationEquivalentEvaporation': {'Description': 'net radiation as a water depth; STICS rnet', 'Type': 'Number', 'UnitOfMeasure': 'mm d-1', 'StatusVariable': 'status.net_radiation_equilibrium.outputs.netRadiationEquivalentEvaporation'}}

    def getoutputslist(self):
        return {'EquilibriumEvaporation.psychrometricConstant': {'Description': 'psychrometric constant; STICS gamma', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.equilibrium_evaporation.inputs.psychrometricConstant'}, 'EquilibriumEvaporation.slopeVapourPressure': {'Description': 'slope of the saturation vapour pressure curve; STICS delt', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.equilibrium_evaporation.inputs.slopeVapourPressure'}, 'EquilibriumEvaporation.netRadiationEquivalentEvaporation': {'Description': 'net radiation as a water depth; STICS rnet', 'Type': 'Number', 'UnitOfMeasure': 'mm d-1', 'StatusVariable': 'status.equilibrium_evaporation.inputs.netRadiationEquivalentEvaporation'}}

    def _ensure_namespaces(self, status):
        if not hasattr(status, 'equilibrium_evaporation'):
            status.equilibrium_evaporation = Printable()
        model = status.equilibrium_evaporation
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'net_radiation_equilibrium'):
            status.net_radiation_equilibrium = Printable()
        model = status.net_radiation_equilibrium
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'psychrometric_constant'):
            status.psychrometric_constant = Printable()
        model = status.psychrometric_constant
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'slope_saturation_vapour_pressure'):
            status.slope_saturation_vapour_pressure = Printable()
        model = status.slope_saturation_vapour_pressure
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'stics_priestley_taylor'):
            status.stics_priestley_taylor = Printable()
        model = status.stics_priestley_taylor
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        return status

    def setparameters(self, status):
        self._ensure_namespaces(status)
        return status

    def initialize(self, status):
        self._ensure_namespaces(status)
        status.equilibrium_evaporation.inputs.psychrometricConstant = status.psychrometric_constant.outputs.psychrometricConstant
        status.equilibrium_evaporation.inputs.slopeVapourPressure = status.slope_saturation_vapour_pressure.outputs.slopeVapourPressure
        status.equilibrium_evaporation.inputs.netRadiationEquivalentEvaporation = status.net_radiation_equilibrium.outputs.netRadiationEquivalentEvaporation
        return status

    def integrate(self, status):
        return status

    def runstep(self, status):
        self._ensure_namespaces(status)
        status.equilibrium_evaporation.inputs.psychrometricConstant = status.psychrometric_constant.outputs.psychrometricConstant
        status.equilibrium_evaporation.inputs.slopeVapourPressure = status.slope_saturation_vapour_pressure.outputs.slopeVapourPressure
        status.equilibrium_evaporation.inputs.netRadiationEquivalentEvaporation = status.net_radiation_equilibrium.outputs.netRadiationEquivalentEvaporation
        return status
