using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using LearnMe.DefineMe;
using LearnMe.RestMe.Models;
using LearnMe.InformMe;
using LearnMe.DefineMe.Capture;
using LearnMe.HepMe;
using LearnMe.PersistMe;
using Newtonsoft.Json;
using LearnMe.RestMe.Repository;
using Microsoft.AspNetCore.Authorization;


namespace LearnMe.RestMe.Controllers
{
    [ApiController]
    //[Authorize]
    [Route("[controller]")]
    public class CaptureController : ControllerBase
    {
        private readonly ITokenRepository _tokenRepository;
        public CaptureController(ITokenRepository p_tokenRepository)
        {
            _tokenRepository = p_tokenRepository;
        }


        [HttpGet]
        public List<string> Get()
        {
            var recruits = new List<string>()
            {
                "John Doe", "Jane Doe","Junir Doe"
            };
            return recruits;
        }


        [AllowAnonymous]
        [HttpPost]
        [Route("authenticate")]
        public IActionResult Authenticate(User userData)
        {
            var token = _tokenRepository.Authenticate(userData);
            if (token == null)
            {
                return Unauthorized();
            }

            return Ok(token);
        }



        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }



        [Route("test")]
        [HttpGet]
        public IEnumerable<string> Test()
        {
            return new string[] { "babe", "nath", "gagan" };
        }


        [HttpPost]
        [Route("CommenceCapture")]
        public APIResponse Commence([FromBody] CaptureCommonData captureParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                if (captureParams == null)
                {
                    throw new Exception("Missing parameter list");
                }

                CaptureIM.CreateMaster(new CaptureMaster() { captureCommonData = captureParams });
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpPost]
        [Route("AddEvent")]
        [Microsoft.AspNetCore.Cors.EnableCors]
        public APIResponse AddEvent([FromBody] APIParameters_AddCapture capturedData)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                CaptureIM.RecordEvent(new CaptureDetail()
                {
                    CaptureId = capturedData.captureId,
                    Timestamp = capturedData.eventTimestamp,
                    EventType = (CaptureEventTypeEnum)Enum.Parse(typeof(CaptureEventTypeEnum), capturedData.eventType),
                    Detail = capturedData.detail
                });
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpPost]
        [Route("ConcludeCapture")]
        public APIResponse Conclude([FromBody] CaptureCommonData captureParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                if (captureParams == null)
                {
                    throw new Exception("Missing parameter list");
                }

                CaptureIM.CreateMaster(new CaptureMaster() { captureCommonData = captureParams });
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpPost]
        [Route("RefineCapture")]
        public string RefineCapture([FromBody] CaptureCommonData captureParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                if (captureParams == null)
                {
                    throw new Exception("Missing parameter list");
                }

                r_result.ResponseData = CaptureIM.GetInteractionDefinition(new CaptureMaster() { captureCommonData = captureParams });
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return JsonConvert.SerializeObject(r_result);
        }



        [HttpPost]
        [Route("HighlightItem")]
        public string HighlightItem([FromBody] CaptureCommonData captureParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                if (captureParams == null)
                {
                    throw new Exception("Missing parameter list");
                }

                r_result.ResponseData = CaptureIM.GetInteractionDefinition(captureParams.captureEventDetail);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return JsonConvert.SerializeObject(r_result);
        }



        [HttpPost]
        [Route("TestCapture")]
        public string TestCapture([FromBody] CaptureCommonData captureParams)
        {
            APIResponse r_result = new APIResponse();
            List<InteractWithElement> interactionSequence = new List<InteractWithElement>();
            InteractWithElement interactionDetailForTargetItem = null;
            try
            {
                if (captureParams == null)
                {
                    throw new Exception("Missing parameter list");
                }
                if (captureParams.captureEventDetail?.Count > 0)
                {
                    interactionDetailForTargetItem = CaptureIM.GetInteractionDefinition(captureParams.captureEventDetail);
                }
                if (interactionDetailForTargetItem == null)
                {
                    interactionDetailForTargetItem = CaptureIM.GetInteractionDefinition(new CaptureMaster() { captureCommonData = captureParams });
                }
                if (captureParams.captureContext == "ActivityRule")
                {
                    var activityRule = ActivityRuleIM.ReadRule(ConversionHelper.ObjToIntegerNullable(captureParams.activityRuleId));
                    interactionSequence.Add(activityRule.HowToScope.FindingProcedure);
                    interactionSequence.Add(activityRule.HowToIdentify?.IdentifyingProcedure);
                }
                else if (captureParams.targetItem == "ElementRuleLocator")
                {
                    interactionSequence.Add(interactionDetailForTargetItem);
                }
                else if (captureParams.targetItem == "ElementRuleIdentification")
                {
                    captureParams.captureId = null;
                    captureParams.targetItem = "ElementRuleLocator";
                    interactionSequence.Add(CaptureIM.GetInteractionDefinition(new CaptureMaster() { captureCommonData = captureParams }));
                    interactionSequence.Add(interactionDetailForTargetItem);
                }
                else if (captureParams.targetItem == "ElementRuleUsage")
                {
                    captureParams.captureId = null;
                    captureParams.targetItem = "ElementRuleLocator";
                    interactionSequence.Add(CaptureIM.GetInteractionDefinition(new CaptureMaster() { captureCommonData = captureParams }));
                    captureParams.targetItem = "ElementRuleIdentification";
                    interactionSequence.Add(CaptureIM.GetInteractionDefinition(new CaptureMaster() { captureCommonData = captureParams }));
                    interactionSequence.Add(interactionDetailForTargetItem);
                }
                else if (captureParams.targetItem == "TabularUsageRule_RowHeaderDefinition")
                {
                    captureParams.captureId = null;
                    captureParams.targetItem = "ElementRuleLocator";
                    interactionSequence.Add(CaptureIM.GetInteractionDefinition(new CaptureMaster() { captureCommonData = captureParams }));
                    captureParams.targetItem = "ElementRuleIdentification";
                    interactionSequence.Add(CaptureIM.GetInteractionDefinition(new CaptureMaster() { captureCommonData = captureParams }));
                    interactionSequence.Add(interactionDetailForTargetItem);
                }
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            r_result.ResponseData = interactionSequence;
            return JsonConvert.SerializeObject(r_result);
        }


        [HttpGet]
        [Route("GetLocatorDefinitionForElementRuleLocator")]
        public string GetLocatorDefinitionForElementRuleLocator(string elementRuleId)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                var elementRule = ElementRuleIM.ReadRule(ConversionHelper.ObjToIntegerNullable(elementRuleId));
                r_result.ResponseData = elementRule?.HowToFindElement?.FindingProcedure;
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return JsonConvert.SerializeObject(r_result);
        }


        [HttpGet]
        [Route("GetInteractionDefinition")]
        public string GetInteractionDefinition(string elementInteractionId)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = new ElementRulePM().GetElementInteraction(ConversionHelper.ObjToIntegerNullable(elementInteractionId));
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return JsonConvert.SerializeObject(r_result);
        }



        [HttpGet]
        [Route("GetInteractionDefinition_Locator")]
        public string GetInteractionDefinition_Locator(string locatorId)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = new InteractWithElement()
                {
                    LocateElementDetail = new LocateElement()
                    {
                        Locator = new ElementRulePM().GetElement(ConversionHelper.ObjToIntegerNullable(locatorId)),
                    }
                };
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return JsonConvert.SerializeObject(r_result);
        }


        [HttpGet]
        [Route("GetLocatorDefinitionForElementRulIdentification")]
        public string GetLocatorDefinitionForElementRulIdentification(string elementRuleId)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                var elementRule = ElementRuleIM.ReadRule(ConversionHelper.ObjToIntegerNullable(elementRuleId));
                r_result.ResponseData = elementRule?.HowToIdentifyElementList[0].HowToIdentifyElement.IdentifyingProcedure;
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return JsonConvert.SerializeObject(r_result);
        }


        [HttpPost]
        [Route("SaveRefinedCapture")]
        public APIResponse SaveRefinedCapture([FromBody] CaptureCommonData captureParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                if (captureParams == null)
                {
                    throw new Exception("Missing parameter list");
                }
                if (captureParams.captureEventDetail?.Count > 0)
                {
                    captureParams.refinedInteractionDetail = CaptureIM.GetInteractionDefinition(captureParams.captureEventDetail);
                }

                if (captureParams.targetItem == "ElementRuleLocator")
                {
                    ElementRuleIM.UpdateElementFindRule(new FindElementRule() { ElementFindRuleId = long.Parse(captureParams.elementRuleLocatorId), FindingProcedure = captureParams.refinedInteractionDetail });
                }
                else if (captureParams.targetItem == "ElementRuleIdentification")
                {
                    ElementRuleIM.UpdateElementIdentificationRule(new IdentifyElementRule()
                    {
                        ElementIdentifyRuleId = long.Parse(captureParams.elementIdentificationRuleId),
                        IdentifyingProcedure = captureParams.refinedInteractionDetail,
                        IsUseFindRule = captureParams.useElementLocatorRule
                    });
                }
                else
                {
                    captureParams.refinedInteractionDetail.ProcedureId = ConversionHelper.ObjToIntegerNullable(captureParams.genericId);
                    new ElementRulePM().UpsertElementInteraction(captureParams.refinedInteractionDetail);
                }
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = $"{ex.Message}\n{ex.StackTrace}";
                if (ex.InnerException != null)
                {
                    r_result.ErrorMessage += $"\n\nInner Exception : {ex.InnerException.Message}\n{ex.InnerException.StackTrace}";
                }
            }
            return r_result;
        }


        [HttpPost]
        [Route("UpdateLocatorDefinitionForElementRuleLocator")]
        public APIResponse UpdateLocatorDefinitionForElementRuleLocator([FromBody] CaptureCommonData captureParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                if (captureParams == null)
                {
                    throw new Exception("Missing parameter list");
                }
                if (captureParams.captureEventDetail?.Count > 0)
                {
                    captureParams.refinedInteractionDetail = CaptureIM.GetInteractionDefinition(captureParams.captureEventDetail);
                }

                ElementRuleIM.UpdateElementFindRule(new FindElementRule() { ElementFindRuleId = long.Parse(captureParams.elementRuleLocatorId), FindingProcedure = captureParams.refinedInteractionDetail });
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpPost]
        [Route("UpdateLocatorDefinitionForElementRuleIdentification")]
        public APIResponse UpdateLocatorDefinitionForElementRuleIdentification([FromBody] CaptureCommonData captureParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                if (captureParams == null)
                {
                    throw new Exception("Missing parameter list");
                }
                if (captureParams.captureEventDetail?.Count > 0)
                {
                    captureParams.refinedInteractionDetail = CaptureIM.GetInteractionDefinition(captureParams.captureEventDetail);
                    if (captureParams.refinedInteractionDetail?.LocateElementDetail != null)
                    {
                        captureParams.refinedInteractionDetail.LocateElementDetail.LocatorDirection = (ElementPathDirectionEnum)Enum.Parse(typeof(ElementPathDirectionEnum), captureParams.locatorDirection);
                    }

                }

                ElementRuleIM.UpdateElementIdentificationRule(new IdentifyElementRule()
                {
                    ElementIdentifyRuleId = long.Parse(captureParams.elementIdentificationRuleId),
                    IdentifyingProcedure = captureParams.refinedInteractionDetail,
                    IsUseFindRule = captureParams.useElementLocatorRule,
                    ConstantIdentifier = captureParams.constantIdentifier,

                });

            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }

        [HttpPost]
        [Route("UpdateGenericLocatorDefinition")]
        public APIResponse UpdateGenericLocatorDefinition([FromBody] CaptureCommonData captureParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                if (captureParams == null)
                {
                    throw new Exception("Missing parameter list");
                }
                if (captureParams.captureEventDetail?.Count > 0)
                {
                    captureParams.refinedInteractionDetail = CaptureIM.GetInteractionDefinition(captureParams.captureEventDetail);
                }

                ElementRuleIM.UpdateGenericLocatorDefinition(ConversionHelper.ObjToIntegerNullable(captureParams.genericId), captureParams.refinedInteractionDetail);

            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpPost]
        [Route("CreateElementRule")]
        public APIResponse CreateElementRule([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = ElementRuleIM.CreateElementRule(configParams.projectId, configParams.genericTitle);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpPost]
        [Route("RenameElementRule")]
        public APIResponse RenameElementRule([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                ElementRuleIM.RenameElementRule(configParams.genericId, configParams.genericTitle);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpPost]
        [Route("RenameElementIdentifyRule")]
        public APIResponse RenameElementIdentifyRule([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                ElementRuleIM.RenameElementIdentifyRule(configParams.genericId, configParams.genericTitle);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }



        [HttpPost]
        [Route("RenameElementUsageRule")]
        public APIResponse RenameElementUsageRule([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                ElementRuleIM.RenameElementUsageRule(configParams.genericId, configParams.genericTitle);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpPost]
        [Route("CreateElementUsageRuleTabularRule")]
        public APIResponse CreateElementUsageRuleTabularRule([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = ElementRuleIM.CreateElementUsageRuleTabularRule(configParams.genericId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }

        [HttpPost]
        [Route("CreateElementTabularUsageRule_FindDataRowProcedure")]
        public APIResponse CreateElementTabularUsageRule_FindDataRowProcedure([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = ElementRuleIM.CreateDataRowProcedureForElementTabularRule(configParams.genericId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }

        [HttpPost]
        [Route("CreateElementTabularUsageRule_FindDataColumnProcedure")]
        public APIResponse CreateElementTabularUsageRule_FindDataColumnProcedure([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = ElementRuleIM.CreateDataColumnProcedureForElementTabularRule(configParams.genericId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }

        [HttpPost]
        [Route("CreateActivityRule_ScopeProcedure")]
        public APIResponse CreateActivityRule_ScopeProcedure([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = ElementRuleIM.CreateScopeProcedureForActivityRule(configParams.genericId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpPost]
        [Route("CreateActivityRule_IdentifyingProcedure")]
        public APIResponse CreateActivityRule_IdentifyingProcedure([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = ElementRuleIM.CreateIdentifyingProcedureForActivityRule(configParams.genericId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }



        [HttpPost]
        [Route("CreateElementTabularCellRule_FindElementProcedure")]
        public APIResponse CreateElementTabularCellRule_FindElementProcedure([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = ElementRuleIM.CreateFindElementProcedureForTabularCellRule(configParams.genericId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }



        [HttpPost]
        [Route("DeleteElementTabularUsageRule_FindDataRowProcedure")]
        public APIResponse DeleteElementTabularUsageRule_FindDataRowProcedure([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                ElementRuleIM.DeleteDataRowProcedureForElementTabularRule(configParams.genericId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }



        [HttpPost]
        [Route("DeleteStandardInput_FindElementDefinition")]
        public APIResponse DeleteStandardInput_FindElementDefinition([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                ElementRuleIM.DeleteFindElementProcedureForElementUsageRule(configParams.genericId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpPost]
        [Route("DeleteStandardInput_SetElementDefinition")]
        public APIResponse DeleteStandardInput_SetElementDefinition([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                ElementRuleIM.DeleteSetElementProcedureForElementUsageRule(configParams.genericId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpPost]
        [Route("DeleteElementTabularUsageRule_FindDataColumnProcedure")]
        public APIResponse DeleteElementTabularUsageRule_FindDataColumnProcedure([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                ElementRuleIM.DeleteDataColumnProcedureForElementTabularRule(configParams.genericId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }



        [HttpPost]
        [Route("DeleteElementTabularCellRule_FindElementProcedure")]
        public APIResponse DeleteElementTabularCellRule_FindElementProcedure([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                ElementRuleIM.DeleteFindElementProcedureForTabularCellRule(configParams.genericId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpPost]
        [Route("CreateElementTabularUsageRule_FindHeaderProcedure")]
        public APIResponse CreateElementTabularUsageRule_FindHeaderProcedure([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = ElementRuleIM.CreateRowHeaderProcedureForElementTabularRule(configParams.genericId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpPost]
        [Route("DeleteElementTabularUsageRule_FindHeaderProcedure")]
        public APIResponse DeleteElementTabularUsageRule_FindHeaderProcedure([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                ElementRuleIM.DeleteRowHeaderProcedureForElementTabularRule(configParams.genericId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpPost]
        [Route("CreateStandardInput_FindElementDefinition")]
        public APIResponse CreateStandardInput_FindElementDefinition([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = ElementRuleIM.CreateFindInputElementProcedureForElementUsageRule(configParams.genericId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }



        [HttpPost]
        [Route("CreateStandardInput_SetElementDefinition")]
        public APIResponse CreateStandardInput_SetElementDefinition([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = ElementRuleIM.CreateSetInputElementProcedureForElementUsageRule(configParams.genericId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }



        [HttpPost]
        [Route("DeleteActivityRule_ScopeProcedure")]
        public APIResponse DeleteActivityRule_ScopeProcedure([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                ElementRuleIM.DeleteScopeProcedureForActivityRule(configParams.genericId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }




        [HttpPost]
        [Route("DeleteActivityRule_IdentificationProcedure")]
        public APIResponse DeleteActivityRule_IdentificationProcedure([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                ElementRuleIM.DeleteIdentificationProcedureForActivityRule(configParams.genericId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }



        [HttpGet]
        [Route("CreateTabularCellRule")]
        public string CreateTabularCellRule(string tabularUsageRuleId)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = ElementRuleIM.CreateTabularCellRule(ConversionHelper.ObjToIntegerNullable(tabularUsageRuleId));
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return JsonConvert.SerializeObject(r_result);
        }

        [HttpPost]
        [Route("CreateProject")]
        public APIResponse CreateProject([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = AdminIM.UpdateProject(new DefineMe.Admin.Project() { ProjectTitle = configParams.genericTitle });
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpPost]
        [Route("CreateActivityRule")]
        public APIResponse CreateActivityRule([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = CaptureIM.CreateActivityRule(configParams.projectId, configParams.genericTitle);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpPost]
        [Route("CreateElementRuleIdentification")]
        public APIResponse CreateElementRuleIdentification([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = CaptureIM.CreateElementRuleIdentification(configParams.projectId, configParams.genericId, configParams.genericTitle);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpPost]
        [Route("CreateElementUsageRule")]
        public APIResponse CreateElementUsageRule([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = CaptureIM.CreateElementUsageRule(configParams.projectId, configParams.genericId, configParams.genericTitle, ConversionHelper.ObjToString(configParams.genericVal1));
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpPost]
        [Route("UpdateElementRuleLocator")]
        public APIResponse UpdateElementRuleLocator([FromBody] APIParameters_ConfigDetail configParams)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = CaptureIM.UpdateElementRuleLocator(configParams.genericId, configParams.genericTitle);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpPost]
        [Route("UpdateElementUsageRule_InputSpecification")]
        public APIResponse UpdateElementUsageRule_InputSpecification([FromBody] APIParameters_InputSpecification inputDetail)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                if (!string.IsNullOrEmpty(inputDetail?.ElementUsageRuleId))
                {
                    r_result.ResponseData = ElementRuleIM.UpdateElementRuleUsage_InputSpecification(new InputSpecification()
                    {
                        ElementUsageRuleId = ConversionHelper.ObjToIntegerNullable(inputDetail.ElementUsageRuleId),
                        InputSpecificationId = string.IsNullOrEmpty(inputDetail.InputSpecificationId) ? null : ConversionHelper.ObjToIntegerNullable(inputDetail.InputSpecificationId),
                        InputText = inputDetail.InputText,
                        InputType = inputDetail.InputType == null ? InputTypeEnum.Unknown : (InputTypeEnum)Enum.Parse(typeof(InputTypeEnum), inputDetail.InputType),
                        IsSelectBeforeInput = inputDetail.IsSelectBeforeInput,
                        IsUseDataValue = inputDetail.IsUseDataValue,
                        SpecialKey = inputDetail.SpecialKey == null ? SpecialKeysEnum.None : (SpecialKeysEnum)Enum.Parse(typeof(SpecialKeysEnum), inputDetail.SpecialKey),
                    });
                }
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }



        [HttpPost]
        [Route("RemoveElementUsageRule_InputSpecification")]
        public APIResponse RemoveElementUsageRule_InputSpecification([FromBody] APIParameters_InputSpecification inputDetail)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                if (!string.IsNullOrEmpty(inputDetail?.ElementUsageRuleId))
                {
                    ElementRuleIM.RemoveElementRuleUsage_InputSpecification(ConversionHelper.ObjToInteger(inputDetail.ElementUsageRuleId));
                }
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpPost]
        [Route("UpdateElementRule_UsageRule")]
        public APIResponse UpdateElementRule_UsageRule([FromBody] APIParameters_ConfigDetail p_param)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                if (!string.IsNullOrEmpty(p_param?.genericId))
                {
                    InputSpecification result = ElementRuleIM.UpdateElementRule_UsageRule(ConversionHelper.ObjToInteger(p_param.genericId), ConversionHelper.ObjToInteger(p_param.genericVal1), ConversionHelper.ObjToInteger(p_param.genericVal2));
                    if (result != null)
                    {
                        r_result.ResponseData = new APIParameters_InputSpecification()
                        {
                            InputSpecificationId = result.InputSpecificationId.Value.ToString(),
                            InputType = ((short)result.InputType).ToString()
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpPost]
        [Route("UpdateTabularCellRule")]
        public APIResponse UpdateTabularCellRule([FromBody] APIParameters_TabularcellRule p_tabularCellRule)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                if (p_tabularCellRule != null)
                {
                    ElementRuleIM.UpdateTabularCellRule(p_tabularCellRule.cellRuleId, p_tabularCellRule.textIdentifier, p_tabularCellRule.positionIdentifier_Start, p_tabularCellRule.positionIdentifier_End,
                        p_tabularCellRule.usageDefintionType, p_tabularCellRule.usageInputType);
                }
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }



        [HttpGet]
        [Route("GetTargetList")]
        public APIResponse GetTargetList(string captureContext, string projectId)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = CaptureIM.GetCaptureTargetList(captureContext, projectId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpGet]
        [Route("GetProjectList")]
        public APIResponse GetProjectList()
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = CaptureIM.GetCaptureProjectList();
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }



        [HttpGet]
        [Route("GetElementRuleList")]
        public APIResponse GetElementRuleList(string projectId)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = CaptureIM.GetElementRuleList(projectId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }



        [HttpGet]
        [Route("GetElementRuleDetail")]
        public string GetElementRuleDetail(string elementRuleId)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = ElementRuleIM.GetElementRule(ConversionHelper.ObjToIntegerNullable(elementRuleId));
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return JsonConvert.SerializeObject(r_result);
        }


        [HttpGet]
        [Route("GetElementUsageRuleList")]
        public APIResponse GetElementUsageRuleList(string projectId)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = CaptureIM.GetElementUsageRuleList(projectId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }

        [HttpGet]
        [Route("GetElementRuleUsageRuleList")]
        public string GetElementRuleUsageRuleList(string elementRuleId)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = ElementRuleIM.GetElementRuleUsageRuleList(ConversionHelper.ObjToIntegerNullable(elementRuleId));
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return JsonConvert.SerializeObject(r_result);
        }


        [HttpGet]
        [Route("GetActivityRuleList")]
        public APIResponse GetActivityRuleList(string projectId)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = CaptureIM.GetActivityRuleList(projectId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpGet]
        [Route("GetActivityRuleDetail")]
        public string GetActivityRuleDetail(string activityRuleId)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = ActivityRuleIM.ReadRule(ConversionHelper.ObjToIntegerNullable(activityRuleId));
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return JsonConvert.SerializeObject(r_result);
        }



        [HttpGet]
        [Route("GetElementIdentificationRuleList")]
        public APIResponse GetElementIdentificationRuleList(string projectId)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = CaptureIM.GetElementIdentificationRuleList(projectId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }


        [HttpGet]
        [Route("GetElementRuleLocator")]
        public APIResponse GetElementRuleLocator(string projectId, string elementRuleId)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = CaptureIM.GetElementRuleLocator(projectId, elementRuleId);
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }

        [HttpGet]
        [Route("UpdateElementRuleIdentificationRule")]
        public APIResponse UpdateElementRuleIdentificationRule(string elementRuleId, string elementIdentificationRuleId)
        {
            APIResponse r_result = new APIResponse();
            try
            {
                r_result.ResponseData = ElementRuleIM.UpdateElementRuleIdentificationRule(ConversionHelper.ObjToIntegerNullable(elementRuleId), ConversionHelper.ObjToIntegerNullable(elementIdentificationRuleId));
            }
            catch (Exception ex)
            {
                r_result.IsSuccess = false;
                r_result.ErrorMessage = ex.Message;
            }
            return r_result;
        }

    }
}
