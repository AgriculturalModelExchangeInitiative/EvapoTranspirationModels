"""Generated Crop2ML-to-eCrops variable mappings."""

from ecrops.Printable import Printable
from ecrops.Step import Step


class LinkInputsToPenmanPotentialET(Step):
    """Map inputs required by PenmanPotentialET."""

    def getparameterslist(self):
        return {}

    def getinputslist(self):
        return {'netRadiation': {'Description': 'net radiation; STICS rnetpen, protocol NETRAD', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': 'status.stics_penman_std.inputs.netRadiation'}, 'latentHeat': {'Description': 'latent heat of vaporisation; STICS L', 'Type': 'Number', 'UnitOfMeasure': 'MJ kg-1', 'StatusVariable': 'status.stics_penman_std.inputs.latentHeat'}, 'slopeVapourPressure': {'Description': 'slope of the saturation vapour pressure curve; STICS deltat', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.stics_penman_std.inputs.slopeVapourPressure'}, 'saturationDeficit': {'Description': 'saturation vapour pressure deficit; STICS dsat', 'Type': 'Number', 'UnitOfMeasure': 'mbar', 'StatusVariable': 'status.stics_penman_std.inputs.saturationDeficit'}, 'windSpeed': {'Description': 'wind speed at 2 m; STICS tvent2m, protocol WIND (there in km d-1, divide by 86.4). See the package README on which height STICS actually passes here', 'Type': 'Number', 'UnitOfMeasure': 'm s-1', 'StatusVariable': 'status.stics_penman_std.inputs.windSpeed'}, 'PsychrometricConstantFromLatentHeat.psychrometricConstant': {'Description': 'psychrometric constant; STICS gamma', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.psychrometric_constant_from_latent_heat.outputs.psychrometricConstant'}}

    def getoutputslist(self):
        return {'PenmanPotentialET.netRadiation': {'Description': 'net radiation; STICS rnetpen, protocol NETRAD', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': 'status.penman_potential_e_t.inputs.netRadiation'}, 'PenmanPotentialET.latentHeat': {'Description': 'latent heat of vaporisation; STICS L', 'Type': 'Number', 'UnitOfMeasure': 'MJ kg-1', 'StatusVariable': 'status.penman_potential_e_t.inputs.latentHeat'}, 'PenmanPotentialET.slopeVapourPressure': {'Description': 'slope of the saturation vapour pressure curve; STICS deltat', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.penman_potential_e_t.inputs.slopeVapourPressure'}, 'PenmanPotentialET.saturationDeficit': {'Description': 'saturation vapour pressure deficit; STICS dsat', 'Type': 'Number', 'UnitOfMeasure': 'mbar', 'StatusVariable': 'status.penman_potential_e_t.inputs.saturationDeficit'}, 'PenmanPotentialET.windSpeed': {'Description': 'wind speed at 2 m; STICS tvent2m, protocol WIND (there in km d-1, divide by 86.4). See the package README on which height STICS actually passes here', 'Type': 'Number', 'UnitOfMeasure': 'm s-1', 'StatusVariable': 'status.penman_potential_e_t.inputs.windSpeed'}, 'PenmanPotentialET.psychrometricConstant': {'Description': 'psychrometric constant; STICS gamma', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.penman_potential_e_t.inputs.psychrometricConstant'}}

    def _ensure_namespaces(self, status):
        if not hasattr(status, 'penman_potential_e_t'):
            status.penman_potential_e_t = Printable()
        model = status.penman_potential_e_t
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'psychrometric_constant_from_latent_heat'):
            status.psychrometric_constant_from_latent_heat = Printable()
        model = status.psychrometric_constant_from_latent_heat
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'stics_penman_std'):
            status.stics_penman_std = Printable()
        model = status.stics_penman_std
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        return status

    def setparameters(self, status):
        self._ensure_namespaces(status)
        return status

    def initialize(self, status):
        self._ensure_namespaces(status)
        status.penman_potential_e_t.inputs.netRadiation = status.stics_penman_std.inputs.netRadiation
        status.penman_potential_e_t.inputs.latentHeat = status.stics_penman_std.inputs.latentHeat
        status.penman_potential_e_t.inputs.slopeVapourPressure = status.stics_penman_std.inputs.slopeVapourPressure
        status.penman_potential_e_t.inputs.saturationDeficit = status.stics_penman_std.inputs.saturationDeficit
        status.penman_potential_e_t.inputs.windSpeed = status.stics_penman_std.inputs.windSpeed
        status.penman_potential_e_t.inputs.psychrometricConstant = status.psychrometric_constant_from_latent_heat.outputs.psychrometricConstant
        return status

    def integrate(self, status):
        return status

    def runstep(self, status):
        self._ensure_namespaces(status)
        status.penman_potential_e_t.inputs.netRadiation = status.stics_penman_std.inputs.netRadiation
        status.penman_potential_e_t.inputs.latentHeat = status.stics_penman_std.inputs.latentHeat
        status.penman_potential_e_t.inputs.slopeVapourPressure = status.stics_penman_std.inputs.slopeVapourPressure
        status.penman_potential_e_t.inputs.saturationDeficit = status.stics_penman_std.inputs.saturationDeficit
        status.penman_potential_e_t.inputs.windSpeed = status.stics_penman_std.inputs.windSpeed
        status.penman_potential_e_t.inputs.psychrometricConstant = status.psychrometric_constant_from_latent_heat.outputs.psychrometricConstant
        return status
