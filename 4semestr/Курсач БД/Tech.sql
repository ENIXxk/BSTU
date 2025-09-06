-- 1. Загрузка CPU по активным сессиям
SELECT 
    r.session_id,
    s.login_name,
    s.host_name,
    r.status,
    r.start_time,
    r.cpu_time,
    r.total_elapsed_time,
    r.logical_reads,
    r.reads,
    r.writes,
    t.text AS running_query
FROM sys.dm_exec_requests r
JOIN sys.dm_exec_sessions s ON r.session_id = s.session_id
CROSS APPLY sys.dm_exec_sql_text(r.sql_handle) AS t
ORDER BY r.cpu_time DESC;

-- 2. Последние тяжёлые запросы (по времени выполнения)
SELECT TOP 10
    qs.execution_count,
    qs.total_elapsed_time / qs.execution_count AS avg_elapsed_time,
    qs.total_logical_reads / qs.execution_count AS avg_logical_reads,
    qs.total_worker_time / qs.execution_count AS avg_cpu,
    SUBSTRING(qt.text, (qs.statement_start_offset / 2) + 1,
              ((CASE qs.statement_end_offset
                  WHEN -1 THEN DATALENGTH(qt.text)
                  ELSE qs.statement_end_offset END
                - qs.statement_start_offset) / 2) + 1) AS query_text
FROM sys.dm_exec_query_stats qs
CROSS APPLY sys.dm_exec_sql_text(qs.sql_handle) AS qt
ORDER BY avg_elapsed_time DESC;

-- 3. Текущие блокировки
SELECT 
    blocking_session_id AS blocker,
    session_id AS blocked,
    wait_type,
    wait_time,
    wait_resource
FROM sys.dm_exec_requests
WHERE blocking_session_id <> 0;

-- 4. Ожидания, влияющие на производительность 
SELECT 
    wait_type, 
    wait_time_ms / 1000.0 AS wait_time_sec,
    waiting_tasks_count,
    100.0 * wait_time_ms / SUM(wait_time_ms) OVER() AS percent_total_waits
FROM sys.dm_os_wait_stats
WHERE wait_type NOT IN ('SLEEP_TASK', 'BROKER_TASK_STOP', 'BROKER_TO_FLUSH', 'SQLTRACE_BUFFER_FLUSH', 'CLR_AUTO_EVENT', 'CLR_MANUAL_EVENT', 'LAZYWRITER_SLEEP', 'XE_DISPATCHER_WAIT', 'XE_TIMER_EVENT')
ORDER BY wait_time_ms DESC;

-- 5. Использование памяти
SELECT 
    physical_memory_in_use_kb / 1024 AS memory_MB_in_use,
    large_page_allocations_kb / 1024 AS large_pages_MB,
    locked_page_allocations_kb / 1024 AS locked_pages_MB,
    page_fault_count,
    memory_utilization_percentage,
    process_physical_memory_low,
    process_virtual_memory_low
FROM sys.dm_os_process_memory;

-- 6. Активные соединения 
SELECT 
    session_id,
    login_name,
    host_name,
    program_name,
    status,
    cpu_time,
    memory_usage,
    total_scheduled_time,
    reads,
    writes
FROM sys.dm_exec_sessions
WHERE is_user_process = 1;
