"""Generated Crop2ML-to-eCrops variable mappings."""

from ecrops.Printable import Printable
from ecrops.Step import Step


class LinkInputsToPenmanPotentialET(Step):
    """Map inputs required by PenmanPotentialET."""

    def getparameterslist(self):
        return {}

    def getinputslist(self):
        return {'windSpeed': {'Description': 'wind speed at 2 m; STICS tvent2m, protocol WIND (there in km d-1, divide by 86.4). See the package README on which height STICS actually passes here', 'Type': 'Number', 'UnitOfMeasure': 'm s-1', 'StatusVariable': 'status.stics_penman.inputs.windSpeed'}, 'PsychrometricConstant.psychrometricConstant': {'Description': 'psychrometric constant; STICS gamma', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.psychrometric_constant.outputs.psychrometricConstant'}, 'SlopeSaturationVapourPressure.slopeVapourPressure': {'Description': 'slope of the saturation vapour pressure curve; STICS deltat', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.slope_saturation_vapour_pressure.outputs.slopeVapourPressure'}, 'SaturationVapourPressureDeficit.saturationDeficit': {'Description': 'saturation vapour pressure deficit; STICS dsat', 'Type': 'Number', 'UnitOfMeasure': 'mbar', 'StatusVariable': 'status.saturation_vapour_pressure_deficit.outputs.saturationDeficit'}, 'LatentHeatOfVaporization.latentHeat': {'Description': 'latent heat of vaporisation; STICS L', 'Type': 'Number', 'UnitOfMeasure': 'MJ kg-1', 'StatusVariable': 'status.latent_heat_of_vaporization.outputs.latentHeat'}, 'NetRadiation.netRadiation': {'Description': 'net radiation; STICS rnetpen, protocol NETRAD', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': 'status.net_radiation.outputs.netRadiation'}}

    def getoutputslist(self):
        return {'PenmanPotentialET.windSpeed': {'Description': 'wind speed at 2 m; STICS tvent2m, protocol WIND (there in km d-1, divide by 86.4). See the package README on which height STICS actually passes here', 'Type': 'Number', 'UnitOfMeasure': 'm s-1', 'StatusVariable': 'status.penman_potential_e_t.inputs.windSpeed'}, 'PenmanPotentialET.psychrometricConstant': {'Description': 'psychrometric constant; STICS gamma', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.penman_potential_e_t.inputs.psychrometricConstant'}, 'PenmanPotentialET.slopeVapourPressure': {'Description': 'slope of the saturation vapour pressure curve; STICS deltat', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.penman_potential_e_t.inputs.slopeVapourPressure'}, 'PenmanPotentialET.saturationDeficit': {'Description': 'saturation vapour pressure deficit; STICS dsat', 'Type': 'Number', 'UnitOfMeasure': 'mbar', 'StatusVariable': 'status.penman_potential_e_t.inputs.saturationDeficit'}, 'PenmanPotentialET.latentHeat': {'Description': 'latent heat of vaporisation; STICS L', 'Type': 'Number', 'UnitOfMeasure': 'MJ kg-1', 'StatusVariable': 'status.penman_potential_e_t.inputs.latentHeat'}, 'PenmanPotentialET.netRadiation': {'Description': 'net radiation; STICS rnetpen, protocol NETRAD', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': 'status.penman_potential_e_t.inputs.netRadiation'}}

    def _ensure_namespaces(self, status):
        if not hasattr(status, 'latent_heat_of_vaporization'):
            status.latent_heat_of_vaporization = Printable()
        model = status.latent_heat_of_vaporization
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'net_radiation'):
            status.net_radiation = Printable()
        model = status.net_radiation
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'penman_potential_e_t'):
            status.penman_potential_e_t = Printable()
        model = status.penman_potential_e_t
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'psychrometric_constant'):
            status.psychrometric_constant = Printable()
        model = status.psychrometric_constant
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'saturation_vapour_pressure_deficit'):
            status.saturation_vapour_pressure_deficit = Printable()
        model = status.saturation_vapour_pressure_deficit
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'slope_saturation_vapour_pressure'):
            status.slope_saturation_vapour_pressure = Printable()
        model = status.slope_saturation_vapour_pressure
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'stics_penman'):
            status.stics_penman = Printable()
        model = status.stics_penman
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        return status

    def setparameters(self, status):
        self._ensure_namespaces(status)
        return status

    def initialize(self, status):
        self._ensure_namespaces(status)
        status.penman_potential_e_t.inputs.windSpeed = status.stics_penman.inputs.windSpeed
        status.penman_potential_e_t.inputs.psychrometricConstant = status.psychrometric_constant.outputs.psychrometricConstant
        status.penman_potential_e_t.inputs.slopeVapourPressure = status.slope_saturation_vapour_pressure.outputs.slopeVapourPressure
        status.penman_potential_e_t.inputs.saturationDeficit = status.saturation_vapour_pressure_deficit.outputs.saturationDeficit
        status.penman_potential_e_t.inputs.latentHeat = status.latent_heat_of_vaporization.outputs.latentHeat
        status.penman_potential_e_t.inputs.netRadiation = status.net_radiation.outputs.netRadiation
        return status

    def integrate(self, status):
        return status

    def runstep(self, status):
        self._ensure_namespaces(status)
        status.penman_potential_e_t.inputs.windSpeed = status.stics_penman.inputs.windSpeed
        status.penman_potential_e_t.inputs.psychrometricConstant = status.psychrometric_constant.outputs.psychrometricConstant
        status.penman_potential_e_t.inputs.slopeVapourPressure = status.slope_saturation_vapour_pressure.outputs.slopeVapourPressure
        status.penman_potential_e_t.inputs.saturationDeficit = status.saturation_vapour_pressure_deficit.outputs.saturationDeficit
        status.penman_potential_e_t.inputs.latentHeat = status.latent_heat_of_vaporization.outputs.latentHeat
        status.penman_potential_e_t.inputs.netRadiation = status.net_radiation.outputs.netRadiation
        return status
