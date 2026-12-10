"""Generated Crop2ML-to-eCrops variable mappings."""

from ecrops.Printable import Printable
from ecrops.Step import Step


class LinkInputsToEquilibriumEvaporation(Step):
    """Map inputs required by EquilibriumEvaporation."""

    def getparameterslist(self):
        return {}

    def getinputslist(self):
        return {'slopeVapourPressure': {'Description': 'slope of the saturation vapour pressure curve; STICS delt', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.stics_priestley_taylor_std.inputs.slopeVapourPressure'}, 'NetRadiationEquivalentEvaporation.netRadiationEquivalentEvaporation': {'Description': 'net radiation as a water depth; STICS rnet', 'Type': 'Number', 'UnitOfMeasure': 'mm d-1', 'StatusVariable': 'status.net_radiation_equivalent_evaporation.outputs.netRadiationEquivalentEvaporation'}, 'PsychrometricConstantFromLatentHeat.psychrometricConstant': {'Description': 'psychrometric constant; STICS gamma', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.psychrometric_constant_from_latent_heat.outputs.psychrometricConstant'}}

    def getoutputslist(self):
        return {'EquilibriumEvaporation.slopeVapourPressure': {'Description': 'slope of the saturation vapour pressure curve; STICS delt', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.equilibrium_evaporation.inputs.slopeVapourPressure'}, 'EquilibriumEvaporation.netRadiationEquivalentEvaporation': {'Description': 'net radiation as a water depth; STICS rnet', 'Type': 'Number', 'UnitOfMeasure': 'mm d-1', 'StatusVariable': 'status.equilibrium_evaporation.inputs.netRadiationEquivalentEvaporation'}, 'EquilibriumEvaporation.psychrometricConstant': {'Description': 'psychrometric constant; STICS gamma', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.equilibrium_evaporation.inputs.psychrometricConstant'}}

    def _ensure_namespaces(self, status):
        if not hasattr(status, 'equilibrium_evaporation'):
            status.equilibrium_evaporation = Printable()
        model = status.equilibrium_evaporation
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'net_radiation_equivalent_evaporation'):
            status.net_radiation_equivalent_evaporation = Printable()
        model = status.net_radiation_equivalent_evaporation
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'psychrometric_constant_from_latent_heat'):
            status.psychrometric_constant_from_latent_heat = Printable()
        model = status.psychrometric_constant_from_latent_heat
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'stics_priestley_taylor_std'):
            status.stics_priestley_taylor_std = Printable()
        model = status.stics_priestley_taylor_std
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        return status

    def setparameters(self, status):
        self._ensure_namespaces(status)
        return status

    def initialize(self, status):
        self._ensure_namespaces(status)
        status.equilibrium_evaporation.inputs.slopeVapourPressure = status.stics_priestley_taylor_std.inputs.slopeVapourPressure
        status.equilibrium_evaporation.inputs.netRadiationEquivalentEvaporation = status.net_radiation_equivalent_evaporation.outputs.netRadiationEquivalentEvaporation
        status.equilibrium_evaporation.inputs.psychrometricConstant = status.psychrometric_constant_from_latent_heat.outputs.psychrometricConstant
        return status

    def integrate(self, status):
        return status

    def runstep(self, status):
        self._ensure_namespaces(status)
        status.equilibrium_evaporation.inputs.slopeVapourPressure = status.stics_priestley_taylor_std.inputs.slopeVapourPressure
        status.equilibrium_evaporation.inputs.netRadiationEquivalentEvaporation = status.net_radiation_equivalent_evaporation.outputs.netRadiationEquivalentEvaporation
        status.equilibrium_evaporation.inputs.psychrometricConstant = status.psychrometric_constant_from_latent_heat.outputs.psychrometricConstant
        return status
