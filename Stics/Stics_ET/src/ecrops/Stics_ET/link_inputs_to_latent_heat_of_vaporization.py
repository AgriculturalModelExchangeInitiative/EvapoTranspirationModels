"""Generated Crop2ML-to-eCrops variable mappings."""

from ecrops.Printable import Printable
from ecrops.Step import Step


class LinkInputsToLatentHeatOfVaporization(Step):
    """Map inputs required by LatentHeatOfVaporization."""

    def getparameterslist(self):
        return {}

    def getinputslist(self):
        return {'meanTemperature': {'Description': 'mean air temperature of the day; STICS tmoy, protocol TAVD', 'Type': 'Number', 'UnitOfMeasure': 'degC', 'StatusVariable': 'status.stics_penman_original.inputs.meanTemperature'}, 'prescribeLatentHeat': {'Description': 'true to impose latentHeatPrescribed, false to compute the latent heat from air temperature as STICS does', 'Type': 'Boolean', 'UnitOfMeasure': '', 'StatusVariable': "status.allparameters['prescribeLatentHeat']"}, 'latentHeatPrescribed': {'Description': 'latent heat of vaporisation imposed when prescribeLatentHeat is true; AgMIP ET2 lambda levels 2.45, 2.49 and 2.43', 'Type': 'Number', 'UnitOfMeasure': 'MJ kg-1', 'StatusVariable': "status.allparameters['latentHeatPrescribed']"}}

    def getoutputslist(self):
        return {'LatentHeatOfVaporization.meanTemperature': {'Description': 'mean air temperature of the day; STICS tmoy, protocol TAVD', 'Type': 'Number', 'UnitOfMeasure': 'degC', 'StatusVariable': 'status.latent_heat_of_vaporization.inputs.meanTemperature'}, 'LatentHeatOfVaporization.prescribeLatentHeat': {'Description': 'true to impose latentHeatPrescribed, false to compute the latent heat from air temperature as STICS does', 'Type': 'Boolean', 'UnitOfMeasure': '', 'StatusVariable': "status.allparameters['prescribeLatentHeat']"}, 'LatentHeatOfVaporization.latentHeatPrescribed': {'Description': 'latent heat of vaporisation imposed when prescribeLatentHeat is true; AgMIP ET2 lambda levels 2.45, 2.49 and 2.43', 'Type': 'Number', 'UnitOfMeasure': 'MJ kg-1', 'StatusVariable': "status.allparameters['latentHeatPrescribed']"}}

    def _ensure_namespaces(self, status):
        if not hasattr(status, 'latent_heat_of_vaporization'):
            status.latent_heat_of_vaporization = Printable()
        model = status.latent_heat_of_vaporization
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'stics_penman_original'):
            status.stics_penman_original = Printable()
        model = status.stics_penman_original
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        return status

    def setparameters(self, status):
        self._ensure_namespaces(status)
        status.allparameters['prescribeLatentHeat'] = status.allparameters['prescribeLatentHeat']
        status.allparameters['latentHeatPrescribed'] = status.allparameters['latentHeatPrescribed']
        return status

    def initialize(self, status):
        self._ensure_namespaces(status)
        status.latent_heat_of_vaporization.inputs.meanTemperature = status.stics_penman_original.inputs.meanTemperature
        return status

    def integrate(self, status):
        return status

    def runstep(self, status):
        self._ensure_namespaces(status)
        status.latent_heat_of_vaporization.inputs.meanTemperature = status.stics_penman_original.inputs.meanTemperature
        return status
