using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Contracts;

namespace L3_WMS_Models.WorkFlowManagement
{
    public interface IWorkFlowable<TStatus> where TStatus : Enum
    {
        TStatus Status { get; set; }
        List<Stage<TStatus>> Stages { get; set; }
        List<StageAudit<TStatus>> StageAudits { get; set; }

        event EventHandler<StageChangedEventArgs<TStatus>>? StageChanged;

        void SetStage(Stage<TStatus> stage);
    }

    public class StageChangedEventArgs<TStatus> : EventArgs where TStatus : Enum
    {
        public Stage<TStatus> Stage { get; }
        public TStatus Status { get; }
        public StageAudit<TStatus> Audit { get; }

        public StageChangedEventArgs(Stage<TStatus> stage, TStatus status, StageAudit<TStatus> audit)
        {
            Stage = stage;
            Status = status;
            Audit = audit;
        }
    }

    [NotMapped]
    public class Stage<TStatus> where TStatus : Enum
    {
        public int Id { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public TStatus Status { get; set; } = default!;
        public StageType? StageType { get; set; }
    }

    public enum StageType
    {
        Incio,
        Fase,
        Bifurcacion,
        Final
    }

    [Table("StageAudits")]
    public class StageAudit<TStatus> where TStatus : Enum
    {
        private Stage<TStatus>? stage;

        [Key]       
        public int Id { get; set; }
        public int EnitityKey { get; set; }
        public string EntityName { get; set; } = string.Empty;
        public DateTime TimeStamp { get; set; }

        [Column("Stage")]
        public string StageValue { get; set; } = string.Empty;


        [NotMapped]
        public Stage<TStatus> Stage { 
            get => stage ??= new Stage<TStatus> { Status = ParseStatus(StageValue), Descripcion = StageValue };
            set {
                stage = value;
                StageValue = value?.Status.ToString() ?? string.Empty;
            }
        }

        private static TStatus ParseStatus(string value)
        {
            var statusType = typeof(TStatus);
            return Enum.TryParse(statusType, value, out var result)
                ? (TStatus)result!
                : default!;
        }
    }
}